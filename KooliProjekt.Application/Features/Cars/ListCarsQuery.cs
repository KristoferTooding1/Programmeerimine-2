using System;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Cars
{
    public class ListCarsQuery : IRequest<OperationResult<PagedResult<CarDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        // Fikseeritud väärtus
        public string Make { get; set; }

        // Tekstiotsing (sisaldab)
        public string Model { get; set; }
        public string RegNum { get; set; }

        // Vahemik: autod, millel on operatsioon selles kuupäevavahemikus
        public DateTime? ServicedFrom { get; set; }
        public DateTime? ServicedTo { get; set; }

        // Erijuhud
        public bool? HasOperations { get; set; }
        public bool? InService { get; set; }
    }
}
