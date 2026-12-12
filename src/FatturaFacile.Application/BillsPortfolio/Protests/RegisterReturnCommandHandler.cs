// <copyright file="RegisterReturnCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.BillsPortfolio.Common;
using FatturaFacile.Application.BillsPortfolio.Lists;
using FatturaFacile.Domain.BillsPortfolio;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BillsPortfolio.Protests;

/// <summary>
/// Handles <see cref="RegisterReturnCommand"/> (Laravel "ProtestService::register"): posts the reversal, opens again the supplier items
/// or the covered installments, opens the case and blocks the customer credit for unpaid and protest.
/// </summary>
/// <param name="effects">The effects.</param>
/// <param name="dossiers">The cases.</param>
/// <param name="preparer">The checks and figures.</param>
/// <param name="ledger">The ledger entries.</param>
/// <param name="schedule">The schedule changes.</param>
/// <param name="blocker">The customer credit block.</param>
/// <param name="trail">The audit trail.</param>
/// <param name="reader">The case reader.</param>
/// <param name="listItems">The list items.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RegisterReturnCommandHandler(
    IRepository<PortfolioEffect> effects,
    IRepository<ProtestDossier> dossiers,
    ReturnPreparer preparer,
    PortfolioLedger ledger,
    ReturnSchedule schedule,
    CustomerCreditBlocker blocker,
    EffectTrail trail,
    DossierReader reader,
    ListItems listItems,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RegisterReturnCommand, DossierDto>
{
    /// <inheritdoc/>
    public Task<DossierDto> Handle(RegisterReturnCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string EventOf(string kind) => kind switch
    {
        DossierKinds.Recall => EffectLifecycleEvent.Recalled,
        DossierKinds.Unpaid => EffectLifecycleEvent.Unpaid,
        _ => EffectLifecycleEvent.Protested,
    };

    private async Task<DossierDto> HandleCoreAsync(RegisterReturnCommand request, CancellationToken cancellationToken)
    {
        var effect = await effects.GetByIdAsync(request.EffectId, cancellationToken).ConfigureAwait(false) ?? throw BillsPortfolioErrors.EffectNotFound();
        var prepared = await preparer.PrepareAsync(effect, request, cancellationToken).ConfigureAwait(false);
        var date = prepared.Entry.Date;
        var origin = effect.Status;
        var entry = await ledger.PostAsync(prepared.Entry, cancellationToken).ConfigureAwait(false);
        var reopened = await schedule.ReopenAsync(effect, date, prepared.Recharged, cancellationToken).ConfigureAwait(false);
        if (prepared.Item is { } item)
        {
            await listItems.ReturnAsync(item, date, cancellationToken).ConfigureAwait(false);
        }

        effect.MarkReturned(prepared.ToStatus);
        effects.Update(effect);

        var prefix = string.Create(CultureInfo.InvariantCulture, $"PD-{date.Year}-");
        var count = await dossiers.CountAsync(d => d.CaseNumber.StartsWith(prefix), cancellationToken).ConfigureAwait(false);
        var dossier = new ProtestDossier(prefix + (count + 1).ToString("D6", CultureInfo.InvariantCulture), effect.Id, prepared.Kind, date);
        dossier.Explain(effect.CustomerId, origin, request.ReasonCode.Value, request.Reason.Value);
        dossier.SetAmounts(effect.Amount, prepared.BankFees, prepared.ProtestFees, prepared.Interest, prepared.Recharged);
        dossier.Link(entry, reopened.Count == 0 ? null : JsonSerializer.Serialize(reopened));
        dossier.Annotate(request.NotaryName.Value, request.Notes.Value);
        await dossiers.AddAsync(dossier, cancellationToken).ConfigureAwait(false);
        await trail.RecordAsync(
            new EffectStep(effect.Id, EventOf(prepared.Kind), prepared.ToStatus, date)
            {
                FromStatus = origin,
                Amount = effect.Amount,
                JournalEntryId = entry,
                DossierId = dossier.Id,
                Notes = request.Reason.Value,
                Financials = new Dictionary<string, object?>(StringComparer.Ordinal)
                {
                    ["bank_fees"] = prepared.BankFees,
                    ["protest_fees"] = prepared.ProtestFees,
                    ["default_interest"] = prepared.Interest,
                    ["recharged"] = prepared.Recharged,
                    ["reason_code"] = request.ReasonCode.Value,
                },
            },
            cancellationToken).ConfigureAwait(false);
        if (DossierKinds.BlocksCredit(prepared.Kind) && effect.CustomerId is { } customer
            && string.Equals(effect.Direction, EffectDirections.Receivable, StringComparison.Ordinal))
        {
            await blocker.BlockAsync(dossier, customer, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.DetailAsync(dossier.Id, cancellationToken).ConfigureAwait(false);
    }
}
