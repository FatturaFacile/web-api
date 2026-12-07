// <copyright file="ListUsTaxNexusQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.UsTax;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ListUsTaxNexusQueryHandlerTests
{
    private readonly UsTaxHarness _harness = new();

    [Fact]
    public async Task Handle_ListsByStateThenStartDay()
    {
        _harness.GrantAccounting();
        _ = _harness.AddNexus("TX", "2024-01-01");
        _ = _harness.AddNexus("CA", "2026-01-01");
        _ = _harness.AddNexus("CA", "2025-01-01", "2025-12-31");

        var rows = await Handler().Handle(new ListUsTaxNexusQuery(), CancellationToken.None);

        Assert.Equal([("CA", "2025-01-01"), ("CA", "2026-01-01"), ("TX", "2024-01-01")], rows.Select(r => (r.State, r.EstablishedOn)));
    }

    [Fact]
    public Task Handle_RefusesAMemberWithoutAnAccountingRole()
    {
        _harness.GrantReadOnly();

        return Assert.ThrowsAsync<ForbiddenAccessException>(() => Handler().Handle(new ListUsTaxNexusQuery(), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private ListUsTaxNexusQueryHandler Handler() => new(_harness.Access, _harness.Nexuses);
}
