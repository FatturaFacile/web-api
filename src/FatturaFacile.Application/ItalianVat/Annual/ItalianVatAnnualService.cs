// <copyright file="ItalianVatAnnualService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ItalianVat.Annual;

/// <summary>
/// Reads and recalculates the annual reconciliation of a year.
/// </summary>
/// <param name="reconciliations">The ItalianVatAnnualReconciliation repository.</param>
/// <param name="settlements">The VatSettlement repository.</param>
/// <param name="rates">The ItalianVatProRataRate repository.</param>
/// <param name="entries">The ItalianVatRegisterEntry repository.</param>
/// <param name="erario">The erario.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ItalianVatAnnualService(
    IRepository<ItalianVatAnnualReconciliation> reconciliations,
    IRepository<VatSettlement> settlements,
    IRepository<ItalianVatProRataRate> rates,
    IRepository<ItalianVatRegisterEntry> entries,
    ItalianVatErarioAccount erario,
    IUnitOfWork unitOfWork)
{
    private const string Italy = "IT";

    /// <summary>Finds the reconciliation of a calculated year.</summary>
    /// <param name="year">The year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reconciliation.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The year was not calculated.</exception>
    public async Task<ItalianVatAnnualReconciliation> FindAsync(int year, CancellationToken cancellationToken) =>
        await ExistingAsync(year, cancellationToken).ConfigureAwait(false) ?? throw ItalianVatRefusals.AnnualMissing(year);

    /// <summary>Calculates, or recalculates, a year and saves it. A finalized year is refused.</summary>
    /// <param name="year">The year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reconciliation.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.ConflictException">The year is finalized.</exception>
    public async Task<ItalianVatAnnualReconciliation> CalculateAsync(int year, CancellationToken cancellationToken)
    {
        var existing = await ExistingAsync(year, cancellationToken).ConfigureAwait(false);
        if (existing is { IsFinalized: true })
        {
            throw ItalianVatRefusals.AnnualFinalized(year);
        }

        var found = await settlements.ListAsync(s => s.Country == Italy && s.Year == year, cancellationToken).ConfigureAwait(false);
        var recorded = await rates.ListAsync(r => r.Year == year, cancellationToken).ConfigureAwait(false);
        var purchases = await entries
            .ListAsync(
                e => e.Year == year && e.RegisterType == ItalianVatVocabulary.Purchases && e.NonDeductibleReason == ItalianVatVocabulary.ReasonProRata,
                cancellationToken)
            .ConfigureAwait(false);
        var balance = await erario.BalanceAsync(year, cancellationToken).ConfigureAwait(false);

        var reconciliation = existing ?? new ItalianVatAnnualReconciliation(year);
        reconciliation.Apply(ItalianVatAnnualCalculator.Calculate(
            new ItalianVatAnnualInput(year, found, recorded.Count == 0 ? null : recorded[0], purchases, balance)));

        if (existing is null)
        {
            await reconciliations.AddAsync(reconciliation, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            reconciliations.Update(reconciliation);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return reconciliation;
    }

    private async Task<ItalianVatAnnualReconciliation?> ExistingAsync(int year, CancellationToken cancellationToken)
    {
        var found = await reconciliations.ListAsync(r => r.Year == year, cancellationToken).ConfigureAwait(false);
        return found.Count == 0 ? null : found[0];
    }
}
