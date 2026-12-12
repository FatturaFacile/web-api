// <copyright file="RechargeDossierCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.BillsPortfolio.Common;
using FatturaFacile.Domain.BillsPortfolio;
using FatturaFacile.Domain.CollectionRemittances;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BillsPortfolio.Protests;

/// <summary>Handles <see cref="RechargeDossierCommand"/> (Laravel "ProtestService::recharge").</summary>
/// <param name="dossiers">The cases.</param>
/// <param name="effects">The effects.</param>
/// <param name="notes">The debit notes.</param>
/// <param name="receivables">The covered installments.</param>
/// <param name="reader">The case reader.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RechargeDossierCommandHandler(
    IRepository<ProtestDossier> dossiers,
    IRepository<PortfolioEffect> effects,
    IRepository<PenaltyDebitNote> notes,
    ReopenedReceivables receivables,
    DossierReader reader,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RechargeDossierCommand, DossierDto>
{
    /// <inheritdoc/>
    public Task<DossierDto> Handle(RechargeDossierCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DossierDto> HandleCoreAsync(RechargeDossierCommand request, CancellationToken cancellationToken)
    {
        var dossier = await dossiers.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw BillsPortfolioErrors.DossierNotFound();
        if (!string.Equals(dossier.RecoveryStatus, RecoveryStatuses.Open, StringComparison.Ordinal))
        {
            throw BillsPortfolioErrors.RecoveryNotAllowed(dossier.RecoveryStatus, RecoveryStatuses.Recharged);
        }

        if (dossier.TotalRechargedAmount <= 0m || dossier.CustomerId is not { } customer)
        {
            throw BillsPortfolioErrors.NothingToRecharge();
        }

        var effect = await effects.GetByIdAsync(dossier.PortfolioEffectId, cancellationToken).ConfigureAwait(false) ?? throw BillsPortfolioErrors.EffectNotFound();
        var covered = await receivables.AllocationsAsync(effect.Id, cancellationToken).ConfigureAwait(false);
        var today = DateOnly.FromDateTime(clock.UtcNow);
        var prefix = string.Create(CultureInfo.InvariantCulture, $"ND-{today.Year}-");
        var count = await notes.CountAsync(n => n.NoteNumber.StartsWith(prefix), cancellationToken).ConfigureAwait(false);
        var note = new PenaltyDebitNote(customer, prefix + (count + 1).ToString("D6", CultureInfo.InvariantCulture), today, effect.Currency, dossier.TotalRechargedAmount);
        note.Describe(covered.Count == 0 ? null : covered[0].InvoiceId, "Spese e interessi effetto " + effect.EffectNumber + " (" + dossier.CaseNumber + ")");
        await notes.AddAsync(note, cancellationToken).ConfigureAwait(false);
        dossier.ChargeBack(note.Id);
        dossiers.Update(dossier);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.DetailAsync(dossier.Id, cancellationToken).ConfigureAwait(false);
    }
}
