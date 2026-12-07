// <copyright file="ListEnasarcoPrincipalStatementsQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Enasarco;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ListEnasarcoPrincipalStatementsQueryHandlerTests
{
    private readonly EnasarcoHarness _harness = new();

    [Fact]
    public async Task Handle_ListsTheStatementsOfTheQuarterOnly()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Accountant);
        _ = _harness.AddStatement(2026, 1, Guid.NewGuid(), 100m, "single_mandate");
        _ = _harness.AddStatement(2026, 1, Guid.NewGuid(), 100m, "multi_mandate");
        _ = _harness.AddStatement(2026, 2, Guid.NewGuid(), 100m);
        _ = _harness.AddStatement(2025, 1, Guid.NewGuid(), 100m);

        var rows = await Handler().Handle(new ListEnasarcoPrincipalStatementsQuery(2026, 1), CancellationToken.None);

        Assert.Equal(["multi_mandate", "single_mandate"], rows.Select(r => r.AgentType));
    }

    [Fact]
    public Task Handle_RefusesAMemberWithoutAnAccountingRole()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.AccountantReadonly);

        return Assert.ThrowsAsync<ForbiddenAccessException>(() => Handler().Handle(new ListEnasarcoPrincipalStatementsQuery(2026, 1), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private ListEnasarcoPrincipalStatementsQueryHandler Handler() => new(_harness.Ledger.Access, _harness.Statements);
}
