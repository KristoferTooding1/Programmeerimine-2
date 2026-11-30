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

            result.Value = await _dbContext.Operations
                .AsNoTracking()
                .Where(x => x.EmployeeId == userId)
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
