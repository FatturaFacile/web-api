// <copyright file="GenerateEnasarcoPrincipalStatementsCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Enasarco;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GenerateEnasarcoPrincipalStatementsCommandHandlerTests
{
    private readonly EnasarcoHarness _harness = new();

    [Fact]
    public async Task Handle_GeneratesTheStatementsAndSavesThem()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Accountant);
        _harness.ConfigurePostingAccounts();
        _ = _harness.AddParameter();
        _ = _harness.AddInvoice(Guid.NewGuid(), new DateOnly(2026, 2, 10), 600m);

        var rows = await Handler().Handle(Command(), CancellationToken.None);

        var row = Assert.Single(rows);
        Assert.Equal(("60.00", "30.00"), (row.TotalDue, row.PrincipalAmount));
        _harness.Ledger.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_AcceptsTheListOfAgentTypes()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Accountant);
        _ = _harness.AddParameter();
        _ = _harness.AddParameter(2026, "multi_mandate");

        var rows = await Handler().Handle(Command() with { AgentTypes = ["multi_mandate"] }, CancellationToken.None);

        Assert.Empty(rows);
    }

    [Fact]
    public Task Handle_RefusesAMemberWithoutAnAccountingRole()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.AccountantReadonly);

        return Assert.ThrowsAsync<ForbiddenAccessException>(() => Handler().Handle(Command(), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private static GenerateEnasarcoPrincipalStatementsCommand Command() => new() { Year = 2026, Quarter = 1, AgentType = "single_mandate" };

    private GenerateEnasarcoPrincipalStatementsCommandHandler Handler() => new(_harness.Ledger.Access, _harness.Service, _harness.Ledger.UnitOfWork.Object);
}
