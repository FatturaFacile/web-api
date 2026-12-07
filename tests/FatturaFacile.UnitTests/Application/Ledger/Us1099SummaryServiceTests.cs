// <copyright file="Us1099SummaryServiceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class Us1099SummaryServiceTests
{
    private readonly Us1099Harness _harness = new();

    [Fact]
    public async Task Summarize_GroupsTheYearPerRecipientAndBoxAndFlagsTheReportableOnes()
    {
        var acme = _harness.AddRecipient("Acme");
        var beta = _harness.AddRecipient("beta", exempt: true);
        var cara = _harness.AddRecipient("Cara", tin: null);
        _ = _harness.AddRecipient("Idle");
        _ = _harness.AddPayment(acme, "2026-01-10", 400m);
        _ = _harness.AddPayment(acme, "2026-12-31", 250m);
        _ = _harness.AddPayment(acme, "2026-06-01", 5m, box: "4");
        _ = _harness.AddPayment(acme, "2026-02-01", 9.99m, "1099-MISC", "2");
        _ = _harness.AddPayment(acme, "2025-12-31", 5000m);
        _ = _harness.AddPayment(acme, "2027-01-01", 5000m);
        _ = _harness.AddPayment(beta, "2026-03-01", 1000m);
        _ = _harness.AddPayment(cara, "2026-03-01", 599.99m);

        var summary = await _harness.Summaries.SummarizeAsync(2026, CancellationToken.None);

        Assert.Equal((2026, "USD"), (summary.Year, summary.Currency));
        Assert.Equal(["Acme", "beta", "Cara"], summary.Recipients.Select(r => r.Name));
        var first = summary.Recipients[0];
        Assert.Equal((acme.Id, "6789", false, false, true, 4, "664.99", true), (first.RecipientId, first.TinLast4, first.IsExempt, first.MissingTin, first.MissingW9, first.PaymentsCount, first.TotalAmount, first.Reportable));
        Assert.Equal(
            [("1099-MISC", "2", 1, "9.99", "10.00", false), ("1099-NEC", "1", 2, "650.00", "600.00", true), ("1099-NEC", "4", 1, "5.00", "0.01", true)],
            first.Boxes.Select(b => (b.FormType, b.Box, b.PaymentsCount, b.Amount, b.Threshold, b.Reportable)));
        Assert.Equal((false, true, false), (summary.Recipients[1].Reportable, summary.Recipients[1].IsExempt, summary.Recipients[1].MissingTin));
        Assert.Equal((false, true), (summary.Recipients[2].Reportable, summary.Recipients[2].MissingTin));
        var form = Assert.Single(summary.Forms);
        Assert.Equal(("1099-NEC", 1, "655.00"), (form.FormType, form.RecipientsCount, form.Amount));
        Assert.Equal((3, 1, 6, "2264.98", "655.00"), (summary.Totals.RecipientsCount, summary.Totals.ReportableRecipientsCount, summary.Totals.PaymentsCount, summary.Totals.TotalAmount, summary.Totals.ReportableAmount));
    }

    [Fact]
    public async Task Summarize_AddsTheReportableBoxesPerForm()
    {
        var first = _harness.AddRecipient("First");
        var second = _harness.AddRecipient("Second");
        _ = _harness.AddPayment(first, "2026-03-01", 700m);
        _ = _harness.AddPayment(first, "2026-03-02", 600m, "1099-MISC", "1");
        _ = _harness.AddPayment(second, "2026-03-03", 10m, "1099-MISC", "2");

        var summary = await _harness.Summaries.SummarizeAsync(2026, CancellationToken.None);

        Assert.Equal(
            [("1099-NEC", 1, "700.00"), ("1099-MISC", 2, "610.00")],
            summary.Forms.OrderByDescending(f => f.FormType, StringComparer.Ordinal).Select(f => (f.FormType, f.RecipientsCount, f.Amount)));
        Assert.Equal(2, summary.Totals.ReportableRecipientsCount);
        Assert.Equal("1310.00", summary.Totals.ReportableAmount);
    }

    [Fact]
    public async Task Summarize_AYearWithoutPaymentsIsEmpty()
    {
        _ = _harness.AddRecipient("Acme");

        var summary = await _harness.Summaries.SummarizeAsync(2026, CancellationToken.None);

        Assert.Empty(summary.Recipients);
        Assert.Empty(summary.Forms);
        Assert.Equal((0, 0, 0, "0.00", "0.00"), (summary.Totals.RecipientsCount, summary.Totals.ReportableRecipientsCount, summary.Totals.PaymentsCount, summary.Totals.TotalAmount, summary.Totals.ReportableAmount));
    }

    [Fact]
    public async Task Summarize_IgnoresPaymentsOfAnUnknownRecipient()
    {
        var gone = _harness.AddRecipient("Gone");
        _ = _harness.AddPayment(gone);
        _ = _harness.Recipients.Items.Remove(gone);

        var summary = await _harness.Summaries.SummarizeAsync(2026, CancellationToken.None);

        Assert.Empty(summary.Recipients);
        Assert.Equal(1, summary.Totals.PaymentsCount);
    }
}
