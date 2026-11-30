using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class DeleteMyOperationCommand : IRequest<OperationResult<int?>>, ITransactional
    {
        public int Id { get; set; }
    }
}
