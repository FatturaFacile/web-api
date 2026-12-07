// <copyright file="ListUs1099PaymentsQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Us1099;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ListUs1099PaymentsQueryHandlerTests
{
    private readonly Us1099Harness _harness = new();

    [Fact]
    public async Task Handle_ListsThePaymentsLatestFirst()
    {
        _harness.GrantAccounting();
        var recipient = _harness.AddRecipient();
        _ = _harness.AddPayment(recipient, "2025-05-01");
        _ = _harness.AddPayment(recipient, "2026-05-01");
        _ = _harness.AddPayment(recipient, "2026-01-01");

        var rows = await Handler().Handle(new ListUs1099PaymentsQuery(), CancellationToken.None);

        Assert.Equal(["2026-05-01", "2026-01-01", "2025-05-01"], rows.Select(r => r.PaidOn));
    }

    [Fact]
    public async Task Handle_FiltersByTheYearIncludingItsFirstAndLastDay()
    {
        _harness.GrantAccounting();
        var recipient = _harness.AddRecipient();
        _ = _harness.AddPayment(recipient, "2025-12-31");
        _ = _harness.AddPayment(recipient, "2026-01-01");
        _ = _harness.AddPayment(recipient, "2026-12-31");
        _ = _harness.AddPayment(recipient, "2027-01-01");

        var rows = await Handler().Handle(new ListUs1099PaymentsQuery(Year: 2026), CancellationToken.None);

        Assert.Equal(["2026-12-31", "2026-01-01"], rows.Select(r => r.PaidOn));
    }

    [Fact]
    public async Task Handle_FiltersByTheRecipientWithOrWithoutAYear()
    {
        _harness.GrantAccounting();
        var first = _harness.AddRecipient("First");
        var second = _harness.AddRecipient("Second");
        _ = _harness.AddPayment(first, "2026-03-01");
        _ = _harness.AddPayment(first, "2025-03-01");
        _ = _harness.AddPayment(second, "2026-03-02");

        var byRecipient = await Handler().Handle(new ListUs1099PaymentsQuery(RecipientId: first.Id), CancellationToken.None);
        var both = await Handler().Handle(new ListUs1099PaymentsQuery(2026, first.Id), CancellationToken.None);

        Assert.Equal(2, byRecipient.Count);
        Assert.All(byRecipient, r => Assert.Equal(first.Id, r.RecipientId));
        Assert.Equal("2026-03-01", Assert.Single(both).PaidOn);
    }

    [Fact]
    public Task Handle_RefusesAMemberWithoutAnAccountingRole()
    {
        _harness.GrantReadOnly();

        return Assert.ThrowsAsync<ForbiddenAccessException>(() => Handler().Handle(new ListUs1099PaymentsQuery(), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private ListUs1099PaymentsQueryHandler Handler() => new(_harness.Access, _harness.Payments);
}
