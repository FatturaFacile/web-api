// <copyright file="RejectF24CommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>Marks an exported delegation as rejected.</summary>
/// <param name="delegations">The delegations.</param>
/// <param name="store">The delegation reader.</param>
/// <param name="time">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RejectF24CommandHandler(IRepository<F24Delegation> delegations, F24DelegationStore store, TimeProvider time, IUnitOfWork unitOfWork) : IRequestHandler<RejectF24Command, F24DelegationDto>
{
    /// <inheritdoc/>
    public Task<F24DelegationDto> Handle(RejectF24Command request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<F24DelegationDto> HandleCoreAsync(RejectF24Command request, CancellationToken cancellationToken)
    {
        var delegation = await store.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!F24DelegationGuard.IsExported(delegation))
        {
            throw F24Errors.NotExported();
        }

        delegation.Status = F24DelegationStatuses.Rejected;
        delegation.RejectedAt = time.GetUtcNow().UtcDateTime;
        delegation.RejectionReason = request.Reason.Value;
        delegations.Update(delegation);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var rows = await store.LinesAsync(delegation.Id, cancellationToken).ConfigureAwait(false);
        return store.Present(delegation, rows);
    }
}
