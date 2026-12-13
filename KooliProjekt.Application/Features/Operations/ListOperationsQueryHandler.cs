using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Operations
{
    public class ListOperationsQueryHandler : IRequestHandler<ListOperationsQuery, OperationResult<PagedResult<OperationDto>>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListOperationsQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<PagedResult<OperationDto>>> Handle(ListOperationsQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<OperationDto>>();
            result.Value = PagedResult<OperationDto>.Empty(request.PageSize);

            var status = request.Status?.Trim();
            var hasStatus = !string.IsNullOrEmpty(status);
            var hasCostRange = request.CostFrom.HasValue || request.CostTo.HasValue;

            // Tingimused, mille korral tulemus on garanteeritult tühi
            if (request.CarId <= 0 || request.EmployeeId <= 0 || request.OperationTypeId <= 0)
            {
                return result;
            }

            if (request.DateFrom > request.DateTo)
            {
                return result;
            }

            if (request.CostFrom > request.CostTo || request.CostTo < 0)
            {
                return result;
            }

            if (request.HasCost == false && hasCostRange)
            {
                return result;
            }

            if (hasStatus && request.IsCompleted == true && status != OperationStatuses.Completed)
            {
                return result;
            }

            if (hasStatus && request.IsCompleted == false && status == OperationStatuses.Completed)
            {
                return result;
            }

            var query = _dbContext.Operations.AsQueryable();

            if (hasStatus)
            {
                query = query.Where(x => x.Status == status);
            }

            if (request.CarId.HasValue)
            {
                query = query.Where(x => x.CarId == request.CarId.Value);
            }

            if (request.EmployeeId.HasValue)
            {
                query = query.Where(x => x.EmployeeId == request.EmployeeId.Value);
            }

            if (request.OperationTypeId.HasValue)
            {
                query = query.Where(x => x.OperationTypeId == request.OperationTypeId.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.RegNum))
            {
                var regNum = request.RegNum.Trim();
                query = query.Where(x => x.Car.RegNum.Contains(regNum));
            }

            if (request.DateFrom.HasValue)
            {
                query = query.Where(x => x.Date >= request.DateFrom.Value);
            }

            if (request.DateTo.HasValue)
            {
                var dateTo = request.DateTo.Value.Date.AddDays(1);
                query = query.Where(x => x.Date < dateTo);
            }

            if (request.CostFrom.HasValue)
            {
                query = query.Where(x => x.Cost >= request.CostFrom.Value);
            }

            if (request.CostTo.HasValue)
            {
                query = query.Where(x => x.Cost <= request.CostTo.Value);
            }

            if (request.IsCompleted.HasValue)
            {
                if (request.IsCompleted.Value)
                {
                    query = query.Where(x => x.Status == OperationStatuses.Completed);
                }
                else
                {
                    query = query.Where(x => x.Status != OperationStatuses.Completed);
                }
            }

            if (request.HasCost.HasValue)
            {
                if (request.HasCost.Value)
                {
                    query = query.Where(x => x.Cost != null);
                }
                else
                {
                    query = query.Where(x => x.Cost == null);
                }
            }

            result.Value = await query
                .AsNoTracking()
                .OrderByDescending(x => x.Date)
                .Select(x => new OperationDto
                {
                    Id = x.Id,
                    Date = x.Date,
                    Status = x.Status,
                    Cost = x.Cost,
                    CarId = x.CarId,
                    CarRegNum = x.Car.RegNum,
                    EmployeeId = x.EmployeeId,
                    EmployeeName = x.Employee.FirstName + " " + x.Employee.LastName,
                    OperationTypeId = x.OperationTypeId,
                    OperationTypeName = x.OperationType.Name
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return result;
        }
    }
}
