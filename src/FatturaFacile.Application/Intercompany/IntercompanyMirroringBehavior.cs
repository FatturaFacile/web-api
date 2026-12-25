// <copyright file="IntercompanyMirroringBehavior.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Runs the intercompany hooks once the outermost command is committed: the posted documents are mirrored and the settled
/// ones carry their payment over.
/// </summary>
/// <typeparam name="TRequest">The request type.</typeparam>
/// <typeparam name="TResponse">The response type.</typeparam>
/// <param name="signals">The signals of the scope.</param>
/// <param name="services">The provider of the hooks, resolved only when there is something to do.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class IntercompanyMirroringBehavior<TRequest, TResponse>(IntercompanyDocumentSignals signals, IServiceProvider services, IUnitOfWork unitOfWork)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    /// <inheritdoc />
    public Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(next);
        return HandleCoreAsync(next, cancellationToken);
    }

    private async Task<TResponse> HandleCoreAsync(RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        signals.Enter();
        var succeeded = false;
        bool outermost;
        TResponse response;
        try
        {
            response = await next(cancellationToken).ConfigureAwait(false);
            succeeded = true;
        }
        finally
        {
            outermost = signals.Leave();
            if (outermost && !succeeded)
            {
                signals.Clear();
            }
        }

        if (outermost && signals.HasPending && !unitOfWork.HasActiveTransaction)
        {
            await services.GetRequiredService<IntercompanyAutoMirror>().ProcessAsync(signals.Drain(), cancellationToken).ConfigureAwait(false);
        }

        return response;
    }
}
