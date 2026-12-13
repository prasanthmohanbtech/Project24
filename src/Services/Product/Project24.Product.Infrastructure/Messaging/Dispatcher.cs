using Microsoft.Extensions.DependencyInjection;
using Project24.Product.Application.Abstractions.Messaging;
using System.Reflection;
using System.Runtime.ExceptionServices;
namespace Project24.Product.Infrastructure.Messaging;
public sealed class Dispatcher(IServiceProvider serviceProvider) : IDispatcher
{
    public Task<TResult> SendAsync<TResult>(ICommand<TResult> command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        return Execute<TResult>(typeof(ICommandHandler<,>), command, cancellationToken);
    }
    public Task<TResult> QueryAsync<TResult>(IQuery<TResult> query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        return Execute<TResult>(typeof(IQueryHandler<,>), query, cancellationToken);
    }
    private Task<TResult> Execute<TResult>(Type definition, object request, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var type = definition.MakeGenericType(request.GetType(), typeof(TResult));
        var handler = serviceProvider.GetRequiredService(type);
        var method = type.GetMethod("HandleAsync") ?? throw new InvalidOperationException("Handler method missing.");
        try { return (Task<TResult>)method.Invoke(handler, new object[] { request, cancellationToken })!; }
        catch (TargetInvocationException ex) when (ex.InnerException is not null)
        { ExceptionDispatchInfo.Capture(ex.InnerException).Throw(); throw; }
    }
}
