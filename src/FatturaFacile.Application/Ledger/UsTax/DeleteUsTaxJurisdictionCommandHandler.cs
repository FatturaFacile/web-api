// <copyright file="DeleteUsTaxJurisdictionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.UsTax;

/// <summary>
/// Handles <see cref="DeleteUsTaxJurisdictionCommand"/>: needs accounting access (Laravel policy "manageSettings"); the
/// jurisdiction is soft-deleted and its rates with it, so no orphan rate stays.
/// </summary>
/// <param name="access">The accounting access check.</param>
/// <param name="jurisdictions">The jurisdiction repository.</param>
/// <param name="rates">The rate repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteUsTaxJurisdictionCommandHandler(LedgerAccountingAccess access, IRepository<UsTaxJurisdiction> jurisdictions, IRepository<UsTaxRate> rates, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteUsTaxJurisdictionCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteUsTaxJurisdictionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteUsTaxJurisdictionCommand command, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var jurisdiction = await jurisdictions.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw UsTaxErrors.JurisdictionMissing();
        foreach (var rate in await rates.ListAsync(r => r.JurisdictionId == jurisdiction.Id, cancellationToken).ConfigureAwait(false))
        {
            rates.Remove(rate);
        }

        jurisdictions.Remove(jurisdiction);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
