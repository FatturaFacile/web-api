// <copyright file="GetEnasarcoSummaryQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Enasarco;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GetEnasarcoSummaryQueryHandlerTests
{
    private readonly EnasarcoHarness _harness = new();

    [Fact]
    public async Task Handle_SummarisesTheWholeYear()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Accountant);
        _ = _harness.AddStatement(2026, 1, Guid.NewGuid(), 100m);
        _ = _harness.AddStatement(2026, 2, Guid.NewGuid(), 200m);
        _ = _harness.AddStatement(2025, 1, Guid.NewGuid(), 300m);

        var summary = await Handler().Handle(new GetEnasarcoSummaryQuery(2026, null), CancellationToken.None);

        Assert.Equal((2, "30.00", 2), (summary.Statements, summary.Totals.TotalDue, summary.Quarters.Count));
    }

    [Fact]
    public async Task Handle_LimitsTheSummaryToTheQuarter()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Accountant);
        _ = _harness.AddStatement(2026, 1, Guid.NewGuid(), 100m);
        _ = _harness.AddStatement(2026, 2, Guid.NewGuid(), 200m);

        var summary = await Handler().Handle(new GetEnasarcoSummaryQuery(2026, 2), CancellationToken.None);

        Assert.Equal((1, "20.00", 2), (summary.Statements, summary.Totals.TotalDue, summary.Quarter));
    }

    [Fact]
    public Task Handle_RefusesAMemberWithoutAnAccountingRole()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.AccountantReadonly);

        return Assert.ThrowsAsync<ForbiddenAccessException>(() => Handler().Handle(new GetEnasarcoSummaryQuery(2026, null), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private GetEnasarcoSummaryQueryHandler Handler() => new(_harness.Ledger.Access, _harness.Statements);
}
