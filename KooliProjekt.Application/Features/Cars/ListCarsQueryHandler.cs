using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Cars
{
    public class ListCarsQueryHandler : IRequestHandler<ListCarsQuery, OperationResult<PagedResult<CarDto>>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListCarsQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<PagedResult<CarDto>>> Handle(ListCarsQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<CarDto>>();
            result.Value = PagedResult<CarDto>.Empty(request.PageSize);

            var hasServiceRange = request.ServicedFrom.HasValue || request.ServicedTo.HasValue;

            // Tingimused, mille korral tulemus on garanteeritult tühi
            if (request.ServicedFrom > request.ServicedTo)
            {
                return result;
            }

            if (request.HasOperations == false && (hasServiceRange || request.InService == true))
            {
                return result;
            }

            var query = _dbContext.Cars.AsQueryable();

            if (!string.IsNullOrWhiteSpace(request.Make))
            {
                var make = request.Make.Trim();
                query = query.Where(x => x.Make == make);
            }

            if (!string.IsNullOrWhiteSpace(request.Model))
            {
                var model = request.Model.Trim();
                query = query.Where(x => x.Model.Contains(model));
            }

            if (!string.IsNullOrWhiteSpace(request.RegNum))
            {
                var regNum = request.RegNum.Trim();
                query = query.Where(x => x.RegNum.Contains(regNum));
            }

            if (hasServiceRange)
            {
                var from = request.ServicedFrom ?? DateTime.MinValue;
                var to = request.ServicedTo?.Date.AddDays(1) ?? DateTime.MaxValue;
                query = query.Where(x => x.Operations.Any(o => o.Date >= from && o.Date < to));
            }

            if (request.HasOperations.HasValue)
            {
                if (request.HasOperations.Value)
                {
                    query = query.Where(x => x.Operations.Any());
                }
                else
                {
                    query = query.Where(x => !x.Operations.Any());
                }
            }

            if (request.InService.HasValue)
            {
                if (request.InService.Value)
                {
                    query = query.Where(x => x.Operations.Any(o => o.Status != OperationStatuses.Completed));
                }
                else
                {
                    query = query.Where(x => !x.Operations.Any(o => o.Status != OperationStatuses.Completed));
                }
            }

            result.Value = await query
                .AsNoTracking()
                .OrderByDescending(x => x.Id)
                .Select(x => new CarDto
                {
                    Id = x.Id,
                    Make = x.Make,
                    Model = x.Model,
                    RegNum = x.RegNum
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return result;
        }
    }
}
