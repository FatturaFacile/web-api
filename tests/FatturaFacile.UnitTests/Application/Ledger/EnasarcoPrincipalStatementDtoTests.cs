// <copyright file="EnasarcoPrincipalStatementDtoTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Enasarco;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class EnasarcoPrincipalStatementDtoTests
{
    [Fact]
    public void From_FormatsTheAmountsWithTwoDecimals()
    {
        var agent = Guid.NewGuid();
        var statement = new EnasarcoHarness().AddStatement(2026, 2, agent, 600m);
        var entry = Guid.NewGuid();
        statement.AttachJournal(entry);

        var dto = EnasarcoPrincipalStatementDto.From(statement);

        Assert.Equal((statement.Id, 2026, 2, agent, "single_mandate", 1), (dto.Id, dto.Year, dto.Quarter, dto.ContactId, dto.AgentType, dto.Documents));
        Assert.Equal(("600.00", "0.00", "600.00", "1000.00", "10.00", "50.00", "30.00", "30.00", "60.00", (Guid?)entry), (dto.Commissions, dto.SubjectBefore, dto.SubjectBase, dto.AnnualCeiling, dto.RatePercent, dto.AgentSharePercent, dto.AgentWithheld, dto.PrincipalAmount, dto.TotalDue, dto.JournalEntryId));
    }

    [Fact]
    public void From_RejectsAMissingStatement() =>
        Assert.Throws<ArgumentNullException>(() => EnasarcoPrincipalStatementDto.From(null!));
}
