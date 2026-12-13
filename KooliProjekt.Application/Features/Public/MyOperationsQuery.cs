using System;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class MyOperationsQuery : IRequest<OperationResult<PagedResult<OperationDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        // Fikseeritud väärtus
        public string Status { get; set; }

        // Vahemik
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }

        // Erijuht
        public bool? IsCompleted { get; set; }
    }
}
