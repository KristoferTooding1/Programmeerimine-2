using System;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Operations
{
    public class ListOperationsQuery : IRequest<OperationResult<PagedResult<OperationDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        // Fikseeritud väärtused
        public string Status { get; set; }
        public int? CarId { get; set; }
        public int? EmployeeId { get; set; }
        public int? OperationTypeId { get; set; }

        // Tekstiotsing auto registreerimisnumbri järgi
        public string RegNum { get; set; }

        // Vahemikud
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public decimal? CostFrom { get; set; }
        public decimal? CostTo { get; set; }

        // Erijuhud
        public bool? IsCompleted { get; set; }
        public bool? HasCost { get; set; }
    }
}
