// <copyright file="EnasarcoPrincipalStatementTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class EnasarcoPrincipalStatementTests
{
    [Fact]
    public void Constructor_KeepsTheIdentityAndBuildsTheLabel()
    {
        var agent = Guid.NewGuid();

        var statement = new EnasarcoPrincipalStatement(2026, 3, agent, "single_mandate");

        Assert.Equal((2026, 3, agent, "single_mandate", "2026-Q3", null), (statement.Year, statement.Quarter, statement.ContactId, statement.AgentType, statement.PeriodLabel, statement.JournalEntryId));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(5)]
    public void Constructor_RejectsAQuarterOutsideOneToFour(int quarter) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new EnasarcoPrincipalStatement(2026, quarter, Guid.NewGuid(), "single_mandate"));

    [Fact]
    public void Apply_StoresTheFiguresAndTheParameters()
    {
        var parameter = new EnasarcoParameter(2026, "single_mandate");
        parameter.Apply(10m, 50m, 1000m, 0m, "Test");
        var statement = new EnasarcoPrincipalStatement(2026, 1, Guid.NewGuid(), "single_mandate");

        statement.Apply(2, 600m, parameter, EnasarcoContribution.Calculate(600m, 700m, parameter), 700m);

        Assert.Equal((2, 600m, 700m, 300m, 1000m, 10m, 50m), (statement.Documents, statement.Commissions, statement.SubjectBefore, statement.SubjectBase, statement.AnnualCeiling, statement.RatePercent, statement.AgentSharePercent));
        Assert.Equal((15m, 15m, 30m), (statement.AgentWithheld, statement.PrincipalAmount, statement.TotalDue));
    }

    [Fact]
    public void Apply_RejectsMissingArguments()
    {
        var statement = new EnasarcoPrincipalStatement(2026, 1, Guid.NewGuid(), "single_mandate");
        var parameter = new EnasarcoParameter(2026, "single_mandate");

        _ = Assert.Throws<ArgumentNullException>(() => statement.Apply(1, 1m, null!, new EnasarcoContribution(0m, 0m, 0m, 0m), 0m));
        _ = Assert.Throws<ArgumentNullException>(() => statement.Apply(1, 1m, parameter, null!, 0m));
    }

    [Fact]
    public void AttachJournal_LinksTheEntry()
    {
        var statement = new EnasarcoPrincipalStatement(2026, 1, Guid.NewGuid(), "single_mandate");
        var entry = Guid.NewGuid();

        statement.AttachJournal(entry);

        Assert.Equal(entry, statement.JournalEntryId);
    }

    [Fact]
    public void AssignTenant_StoresTheTenant()
    {
        var statement = new EnasarcoPrincipalStatement(2026, 1, Guid.NewGuid(), "single_mandate");
        var tenant = Guid.NewGuid();

        statement.AssignTenant(tenant);

        Assert.Equal(tenant, statement.TenantId);
    }
}
