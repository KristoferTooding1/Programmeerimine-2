using System;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.OperationTypes
{
    public class ListOperationTypesQuery : IRequest<OperationResult<PagedResult<OperationTypeDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        // Tekstiotsing
        public string Name { get; set; }
        public string Description { get; set; }

        // Vahemik: tüübid, mida kasutati selles kuupäevavahemikus
        public DateTime? UsedFrom { get; set; }
        public DateTime? UsedTo { get; set; }

        // Erijuht: kas tüüpi on üldse kasutatud
        public bool? IsUsed { get; set; }
    }
}
