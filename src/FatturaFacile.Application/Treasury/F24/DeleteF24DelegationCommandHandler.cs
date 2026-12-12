// <copyright file="DeleteF24DelegationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>Handles <see cref="DeleteF24DelegationCommand"/>.</summary>
/// <param name="delegations">The delegations.</param>
/// <param name="lines">The lines.</param>
/// <param name="store">The delegation reader.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteF24DelegationCommandHandler(IRepository<F24Delegation> delegations, IRepository<F24DelegationLine> lines, F24DelegationStore store, IUnitOfWork unitOfWork) : IRequestHandler<DeleteF24DelegationCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteF24DelegationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteF24DelegationCommand request, CancellationToken cancellationToken)
    {
        var delegation = await store.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        F24DelegationGuard.EnsureEditable(delegation);
        foreach (var line in await store.LinesAsync(delegation.Id, cancellationToken).ConfigureAwait(false))
        {
            lines.Remove(line);
        }

        delegations.Remove(delegation);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
