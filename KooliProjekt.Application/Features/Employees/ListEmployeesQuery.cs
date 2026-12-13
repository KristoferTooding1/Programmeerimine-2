using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Employees
{
    public class ListEmployeesQuery : IRequest<OperationResult<PagedResult<EmployeeDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        // Tekstiotsing: ees- või perekonnanimi
        public string Name { get; set; }
        public string Email { get; set; }

        // Fikseeritud väärtus
        public string Role { get; set; }

        // Vahemik: tehtud operatsioonide arv
        public int? MinOperations { get; set; }
        public int? MaxOperations { get; set; }

        // Erijuht
        public bool? HasOperations { get; set; }
    }
}
