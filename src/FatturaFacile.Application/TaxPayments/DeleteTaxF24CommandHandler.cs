// <copyright file="DeleteTaxF24CommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TaxPayments;
using MediatR;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Handles <see cref="DeleteTaxF24Command"/>.</summary>
/// <param name="store">The delegations.</param>
/// <param name="delegations">The delegations, to remove one.</param>
/// <param name="lines">The lines.</param>
/// <param name="reservations">The credits.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteTaxF24CommandHandler(
    TaxF24Store store,
    IRepository<TaxF24Delegation> delegations,
    IRepository<TaxF24Line> lines,
    TaxCreditReservations reservations,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteTaxF24Command, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteTaxF24Command request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteTaxF24Command request, CancellationToken cancellationToken)
    {
        var delegation = await store.RequireEditableAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var rows = await store.LinesOfAsync(delegation.Id, cancellationToken).ConfigureAwait(false);
        await reservations.ReleaseAsync(rows, cancellationToken).ConfigureAwait(false);
        foreach (var line in rows)
        {
            lines.Remove(line);
        }

        delegations.Remove(delegation);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
