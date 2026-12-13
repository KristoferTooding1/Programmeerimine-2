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

namespace KooliProjekt.Application.Features.OperationTypes
{
    public class ListOperationTypesQueryHandler : IRequestHandler<ListOperationTypesQuery, OperationResult<PagedResult<OperationTypeDto>>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListOperationTypesQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<PagedResult<OperationTypeDto>>> Handle(ListOperationTypesQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<OperationTypeDto>>();
            result.Value = PagedResult<OperationTypeDto>.Empty(request.PageSize);

            var hasUsedRange = request.UsedFrom.HasValue || request.UsedTo.HasValue;

            // Tingimused, mille korral tulemus on garanteeritult tühi
            if (request.UsedFrom > request.UsedTo)
            {
                return result;
            }

            if (request.IsUsed == false && hasUsedRange)
            {
                return result;
            }

            var query = _dbContext.OperationTypes.AsQueryable();

            if (!string.IsNullOrWhiteSpace(request.Name))
            {
                var name = request.Name.Trim();
                query = query.Where(x => x.Name.Contains(name));
            }

            if (!string.IsNullOrWhiteSpace(request.Description))
            {
                var description = request.Description.Trim();
                query = query.Where(x => x.Description.Contains(description));
            }

            if (hasUsedRange)
            {
                var from = request.UsedFrom ?? DateTime.MinValue;
                var to = request.UsedTo?.Date.AddDays(1) ?? DateTime.MaxValue;
                query = query.Where(x => x.Operations.Any(o => o.Date >= from && o.Date < to));
            }

            if (request.IsUsed.HasValue)
            {
                if (request.IsUsed.Value)
                {
                    query = query.Where(x => x.Operations.Any());
                }
                else
                {
                    query = query.Where(x => !x.Operations.Any());
                }
            }

            result.Value = await query
                .AsNoTracking()
                .OrderBy(x => x.Name)
                .Select(x => new OperationTypeDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    Description = x.Description
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return result;
        }
    }
}
