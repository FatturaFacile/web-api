// <copyright file="IssueMessaInMoraCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.DebtCollection.Common;
using FatturaFacile.Application.DebtCollection.Dispatch;
using FatturaFacile.Application.DebtCollection.Dossiers;
using FatturaFacile.Application.DebtCollection.Notices;
using FatturaFacile.Application.DebtCollection.Proposals;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.DebtCollection;
using MediatR;

namespace FatturaFacile.Application.DebtCollection.MessaInMora;

/// <summary>Handles <see cref="IssueMessaInMoraCommand"/>.</summary>
/// <param name="selector">The selector of the overdue items.</param>
/// <param name="policies">The policy resolver.</param>
/// <param name="rates">The interest rate resolver.</param>
/// <param name="ledger">The interest already posted.</param>
/// <param name="writer">The notice writer.</param>
/// <param name="dispatcher">The notice dispatcher.</param>
/// <param name="reader">The notice reader.</param>
/// <param name="calendar">The calendar of the company.</param>
public sealed class IssueMessaInMoraCommandHandler(
    OverdueSelector selector,
    PolicyResolver policies,
    InterestRateResolver rates,
    NoticeInterestLedger ledger,
    NoticeWriter writer,
    NoticeDispatcher dispatcher,
    NoticeReader reader,
    ITenantCalendar calendar)
    : IRequestHandler<IssueMessaInMoraCommand, NoticeDto>
{
    private const int FinalLevel = 3;

    /// <inheritdoc/>
    public Task<NoticeDto> Handle(IssueMessaInMoraCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<NoticeDto> HandleCoreAsync(IssueMessaInMoraCommand request, CancellationToken cancellationToken)
    {
        var asOf = request.AsOf.Value ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var selection = await selector
            .SelectAsync(request.CustomerId.Value!.Value, ClmValidation.ParseUuids(request.ReceivableItemIds.Value), asOf, DebtJurisdictions.Italy, cancellationToken)
            .ConfigureAwait(false);
        var policy = await policies.ResolveAsync(DebtJurisdictions.Italy, selection.Currency, selection.Customer.Id, cancellationToken).ConfigureAwait(false)
            ?? throw DebtCollectionErrors.NoPolicy();
        var final = policy.Levels.OrderByDescending(l => l.Level).FirstOrDefault() ?? throw DebtNoticeErrors.InvalidLevel();
        var periods = await rates.PeriodsAsync(DebtJurisdictions.Italy, cancellationToken).ConfigureAwait(false);
        var posted = await ledger.PostedAsync([.. selection.Items.Select(i => i.Id)], cancellationToken).ConfigureAwait(false);
        var lines = selection.Items.Select(item =>
        {
            var priced = ProposalBuilder.PriceInterest(item.OpenAmount, item.DueDate, asOf, policy.Policy, periods, posted.GetValueOrDefault(item.Id));
            return new NoticeLineDraft(item.Id, item.DocumentNumber, item.DueDate, InterestCalculator.Round2(item.OpenAmount), priced.Interest, priced.Days, priced.RatePercent);
        }).ToList();
        var draft = new NoticeDraft(
            selection.Customer,
            DunningNoticeKinds.MessaInMora,
            DebtJurisdictions.Italy,
            selection.Currency,
            FinalLevel,
            lines,
            InterestCalculator.Round2(final.FeeAmount),
            asOf,
            asOf.AddDays(Math.Max(1, final.DeadlineDays)),
            DunningChannels.Pec,
            NoticeWriter.LocaleFor(selection.Customer, request.Locale.Value),
            DunningTemplateCodes.MessaInMora,
            PostCharges: true);
        var notice = await writer.PersistAsync(draft, cancellationToken).ConfigureAwait(false);
        if (request.SendPec.Value ?? false)
        {
            await dispatcher.SendAsync(notice, DunningChannels.Pec, cancellationToken).ConfigureAwait(false);
        }

        return await reader.PresentAsync(notice, cancellationToken).ConfigureAwait(false);
    }
}
