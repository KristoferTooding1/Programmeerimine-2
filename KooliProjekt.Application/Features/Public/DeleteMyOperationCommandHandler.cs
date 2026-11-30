using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class DeleteMyOperationCommandHandler : IRequestHandler<DeleteMyOperationCommand, OperationResult<int?>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public DeleteMyOperationCommandHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<int?>> Handle(DeleteMyOperationCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<int?>();

            var userId = _userProvider.GetUserId();
            if (userId == null)
            {
                return result.AddError("User not found");
            }

            // Kasutaja saab kustutada ainult endale määratud operatsioone
            var operation = await _dbContext.Operations
                .Where(x => x.Id == request.Id && x.EmployeeId == userId)
                .FirstOrDefaultAsync(cancellationToken);
            if (operation == null)
            {
                return result;
            }

            result.Value = operation.Id;

            _dbContext.Operations.Remove(operation);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return result;
        }
    }
}
