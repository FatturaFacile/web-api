// <copyright file="ListEnasarcoParametersQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Enasarco;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ListEnasarcoParametersQueryHandlerTests
{
    private readonly EnasarcoHarness _harness = new();

    [Fact]
    public async Task Handle_ListsTheLatestYearFirstThenByAgentType()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Accountant);
        _ = _harness.AddParameter(2025, "single_mandate");
        _ = _harness.AddParameter(2026, "single_mandate");
        _ = _harness.AddParameter(2026, "multi_mandate");

        var rows = await Handler().Handle(new ListEnasarcoParametersQuery(), CancellationToken.None);

        Assert.Equal([(2026, "multi_mandate"), (2026, "single_mandate"), (2025, "single_mandate")], rows.Select(r => (r.Year, r.AgentType)));
    }

    [Fact]
    public Task Handle_RefusesAMemberWithoutAnAccountingRole()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.AccountantReadonly);

        return Assert.ThrowsAsync<ForbiddenAccessException>(() => Handler().Handle(new ListEnasarcoParametersQuery(), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private ListEnasarcoParametersQueryHandler Handler() => new(_harness.Ledger.Access, _harness.Parameters);
}
