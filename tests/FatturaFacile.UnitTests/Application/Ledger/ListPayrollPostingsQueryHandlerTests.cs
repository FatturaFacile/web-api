// <copyright file="ListPayrollPostingsQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Payroll;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ListPayrollPostingsQueryHandlerTests
{
    private readonly LedgerHarness _harness = new();
    private readonly InMemoryRepository<PayrollLedgerPosting> _postings = new();

    public ListPayrollPostingsQueryHandlerTests()
    {
        _ = _harness.AddMembership(TenantRoles.Owner);
        var older = new PayrollLedgerPosting(Guid.NewGuid(), new DateOnly(2026, 2, 28), "EUR", "{}");
        older.MarkReversed();
        _postings.Items.Add(older);
        _postings.Items.Add(new PayrollLedgerPosting(Guid.NewGuid(), new DateOnly(2026, 3, 31), "EUR", "{}"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public async Task Handle_WithoutAStatusListsEveryRunNewestFirst(string? status)
    {
        var rows = await Handler().Handle(new ListPayrollPostingsQuery(status), CancellationToken.None);

        Assert.Equal(["2026-03-31", "2026-02-28"], rows.Select(r => r.RunDate));
    }

    [Fact]
    public async Task Handle_FiltersByStatus()
    {
        var rows = await Handler().Handle(new ListPayrollPostingsQuery(PayrollPostingStatuses.Reversed), CancellationToken.None);

        Assert.Equal("2026-02-28", Assert.Single(rows).RunDate);
    }

    [Fact]
    public async Task Handle_RefusesACallerWithoutAnAccountingRole()
    {
        var handler = new ListPayrollPostingsQueryHandler(new LedgerHarness().Access, _postings);

        await Assert.ThrowsAsync<ForbiddenAccessException>(() => handler.Handle(new ListPayrollPostingsQuery(Status: null), CancellationToken.None));
    }

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private ListPayrollPostingsQueryHandler Handler() => new(_harness.Access, _postings);
}
