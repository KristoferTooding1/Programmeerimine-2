using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class MyOperationsQueryHandler : IRequestHandler<MyOperationsQuery, OperationResult<PagedResult<OperationDto>>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public MyOperationsQueryHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<PagedResult<OperationDto>>> Handle(MyOperationsQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<OperationDto>>();

            var userId = _userProvider.GetUserId();
            if (userId == null)
            {
                return result.AddError("User not found");
            }

            result.Value = PagedResult<OperationDto>.Empty(request.PageSize);

            var status = request.Status?.Trim();
            var hasStatus = !string.IsNullOrEmpty(status);

            // Tingimused, mille korral tulemus on garanteeritult tühi
            if (request.DateFrom > request.DateTo)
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

            var query = _dbContext.Operations.Where(x => x.EmployeeId == userId);

            if (hasStatus)
            {
                query = query.Where(x => x.Status == status);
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
