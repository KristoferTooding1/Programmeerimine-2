using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Employees
{
    public class ListEmployeesQueryHandler : IRequestHandler<ListEmployeesQuery, OperationResult<PagedResult<EmployeeDto>>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListEmployeesQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<PagedResult<EmployeeDto>>> Handle(ListEmployeesQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<EmployeeDto>>();
            result.Value = PagedResult<EmployeeDto>.Empty(request.PageSize);

            // Tingimused, mille korral tulemus on garanteeritult tühi
            if (request.MaxOperations < 0)
            {
                return result;
            }

            if (request.MinOperations > request.MaxOperations)
            {
                return result;
            }

            if (request.HasOperations == false && request.MinOperations > 0)
            {
                return result;
            }

            if (request.HasOperations == true && request.MaxOperations == 0)
            {
                return result;
            }

            var query = _dbContext.Employees.AsQueryable();

            if (!string.IsNullOrWhiteSpace(request.Name))
            {
                var name = request.Name.Trim();
                query = query.Where(x => (x.FirstName + " " + x.LastName).Contains(name));
            }

            if (!string.IsNullOrWhiteSpace(request.Email))
            {
                var email = request.Email.Trim();
                query = query.Where(x => x.Email.Contains(email));
            }

            if (!string.IsNullOrWhiteSpace(request.Role))
            {
                var role = request.Role.Trim();
                query = query.Where(x => x.Role == role);
            }

            if (request.MinOperations.HasValue)
            {
                query = query.Where(x => x.Operations.Count() >= request.MinOperations.Value);
            }

            if (request.MaxOperations.HasValue)
            {
                query = query.Where(x => x.Operations.Count() <= request.MaxOperations.Value);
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

            result.Value = await query
                .AsNoTracking()
                .OrderBy(x => x.LastName).ThenBy(x => x.FirstName)
                .Select(x => new EmployeeDto
                {
                    Id = x.Id,
                    FirstName = x.FirstName,
                    LastName = x.LastName,
                    Email = x.Email,
                    Role = x.Role
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return result;
        }
    }
}
