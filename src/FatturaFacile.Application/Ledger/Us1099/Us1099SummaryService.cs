// <copyright file="Us1099SummaryService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.Us1099;

/// <summary>
/// Builds the 1099 summary of a year (Laravel "Us1099SummaryService" summary): the payments of the year are grouped per recipient and
/// per box; a box is reportable when its total reaches the threshold of the box, and a recipient is reportable when it is not exempt
/// and has a reportable box. The totals per form add up the reportable boxes.
/// </summary>
/// <param name="recipients">The recipient repository.</param>
/// <param name="payments">The payment repository.</param>
public sealed class Us1099SummaryService(IRepository<Us1099Recipient> recipients, IRepository<Us1099Payment> payments)
{
    /// <summary>
    /// Summarizes a year.
    /// </summary>
    /// <param name="year">The calendar year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The summary.</returns>
    public async Task<Us1099SummaryDto> SummarizeAsync(int year, CancellationToken cancellationToken)
    {
        var (first, last) = Us1099Years.Bounds(year);
        var paid = await payments.ListAsync(p => p.PaidOn >= first && p.PaidOn <= last, cancellationToken).ConfigureAwait(false);
        var byRecipient = paid.GroupBy(p => p.RecipientId).ToDictionary(g => g.Key, g => g.ToList());
        var known = await recipients.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        var rows = known
            .Where(r => byRecipient.ContainsKey(r.Id))
            .OrderBy(r => r.Name, StringComparer.OrdinalIgnoreCase)
            .ThenBy(r => r.Id)
            .Select(r => Position(r, byRecipient[r.Id]))
            .ToList();

        var reportable = rows.Where(row => row.Dto.Reportable).ToList();
        var forms = Us1099Vocabulary.Forms
            .Select(form => FormTotal(form, reportable))
            .Where(total => total.RecipientsCount > 0)
            .ToList();
        var totals = new Us1099SummaryTotalsDto(
            rows.Count,
            reportable.Count,
            paid.Count,
            VatSettlementDto.Two(paid.Sum(p => p.Amount)),
            VatSettlementDto.Two(reportable.Sum(row => row.ReportableAmount)));
        return new Us1099SummaryDto(year, Us1099Vocabulary.Currency, [.. rows.Select(row => row.Dto)], forms, totals);
    }

    private static RecipientPosition Position(Us1099Recipient recipient, List<Us1099Payment> paid)
    {
        List<BoxPosition> boxes =
        [
            .. paid
                .GroupBy(p => (p.FormType, p.Box))
                .OrderBy(g => g.Key.FormType, StringComparer.Ordinal)
                .ThenBy(g => g.Key.Box.Length)
                .ThenBy(g => g.Key.Box, StringComparer.Ordinal)
                .Select(g => BoxTotal(g.Key.FormType, g.Key.Box, [.. g])),
        ];
        var reportable = !recipient.IsExempt && boxes.Exists(b => b.Reportable);
        var dto = new Us1099SummaryRecipientDto(
            recipient.Id,
            recipient.Name,
            recipient.TinLast4,
            recipient.DefaultForm,
            recipient.IsExempt,
            recipient.TinLast4 is null,
            recipient.W9ReceivedOn is null,
            paid.Count,
            VatSettlementDto.Two(paid.Sum(p => p.Amount)),
            reportable,
            [.. boxes.Select(b => b.Dto)]);
        return new RecipientPosition(dto, boxes);
    }

    private static BoxPosition BoxTotal(string form, string box, List<Us1099Payment> paid)
    {
        var amount = paid.Sum(p => p.Amount);
        var threshold = Us1099Vocabulary.ThresholdOf(form, box) ?? Us1099Vocabulary.ReportingThreshold;
        var reportable = amount >= threshold;
        return new BoxPosition(new Us1099SummaryBoxDto(form, box, paid.Count, VatSettlementDto.Two(amount), VatSettlementDto.Two(threshold), reportable), form, amount, reportable);
    }

    private static Us1099SummaryFormDto FormTotal(string form, List<RecipientPosition> reportable)
    {
        var boxes = reportable.Select(row => row.Boxes.FindAll(b => b.Reportable && string.Equals(b.Form, form, StringComparison.Ordinal))).Where(found => found.Count > 0).ToList();
        return new Us1099SummaryFormDto(form, boxes.Count, VatSettlementDto.Two(boxes.Sum(found => found.Sum(b => b.Amount))));
    }

    private sealed record BoxPosition(Us1099SummaryBoxDto Dto, string Form, decimal Amount, bool Reportable);

    private sealed record RecipientPosition(Us1099SummaryRecipientDto Dto, List<BoxPosition> Boxes)
    {
        public decimal ReportableAmount => Boxes.Where(b => b.Reportable).Sum(b => b.Amount);
    }
}
