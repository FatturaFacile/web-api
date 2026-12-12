// <copyright file="MarkF24PaidCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>Handles <see cref="MarkF24PaidCommand"/>.</summary>
/// <param name="delegations">The delegations.</param>
/// <param name="store">The delegation reader.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class MarkF24PaidCommandHandler(IRepository<F24Delegation> delegations, F24DelegationStore store, IUnitOfWork unitOfWork) : IRequestHandler<MarkF24PaidCommand, F24DelegationDto>
{
    /// <inheritdoc/>
    public Task<F24DelegationDto> Handle(MarkF24PaidCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<F24DelegationDto> HandleCoreAsync(MarkF24PaidCommand request, CancellationToken cancellationToken)
    {
        var delegation = await store.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(delegation.Status, F24DelegationStatuses.Generated, StringComparison.Ordinal))
        {
            throw F24Errors.NotGenerated();
        }

        delegation.Status = F24DelegationStatuses.Paid;
        delegations.Update(delegation);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return store.Present(delegation, await store.LinesAsync(delegation.Id, cancellationToken).ConfigureAwait(false));
    }
}
