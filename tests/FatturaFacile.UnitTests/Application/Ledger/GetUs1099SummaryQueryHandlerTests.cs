// <copyright file="GetUs1099SummaryQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Us1099;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GetUs1099SummaryQueryHandlerTests
{
    private readonly Us1099Harness _harness = new();

    [Fact]
    public async Task Handle_SummarizesTheRequestedYear()
    {
        _harness.GrantAccounting();
        var recipient = _harness.AddRecipient();
        _ = _harness.AddPayment(recipient, "2026-03-01", 700m);
        _ = _harness.AddPayment(recipient, "2025-03-01", 100m);

        var summary = await Handler().Handle(new GetUs1099SummaryQuery(2026), CancellationToken.None);

        Assert.Equal((2026, "700.00", 1), (summary.Year, summary.Totals.TotalAmount, summary.Totals.ReportableRecipientsCount));
    }

    [Fact]
    public Task Handle_RefusesAMemberWithoutAnAccountingRole()
    {
        _harness.GrantReadOnly();

        return Assert.ThrowsAsync<ForbiddenAccessException>(() => Handler().Handle(new GetUs1099SummaryQuery(2026), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private GetUs1099SummaryQueryHandler Handler() => new(_harness.Access, _harness.Summaries);
}
