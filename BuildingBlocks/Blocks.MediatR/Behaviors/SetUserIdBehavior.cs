namespace Blocks.MediatR.Behaviors;

using Blocks.Domain;

public class SetUserIdBehavior<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IAuditableAction
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        request.CreatedById = 1; // Todo will tack userid from JWT Token

        return await next(cancellationToken);
    }
}
