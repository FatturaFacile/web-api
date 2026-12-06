// <copyright file="DeleteStatementSchemeCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger;
using FatturaFacile.Application.Ledger.StatementSchemes;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class DeleteStatementSchemeCommandHandlerTests
{
    private readonly LedgerHarness _harness = new();

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_RejectsAnUnknownScheme()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => CreateHandler().Handle(new DeleteStatementSchemeCommand(Guid.NewGuid()), CancellationToken.None));

        Assert.Equal(LedgerErrors.StatementSchemeNotFound, error.Code);
    }

    [Fact]
    public async Task Handle_RemovesTheSchemeAndItsRowsOnly()
    {
        var scheme = new StatementScheme("Income", StatementSchemeRules.IncomeStatement, null);
        var other = new StatementScheme("Balance", StatementSchemeRules.BalanceSheet, null);
        _harness.StatementSchemes.Items.Add(scheme);
        _harness.StatementSchemes.Items.Add(other);
        _harness.StatementRows.Items.Add(Row(scheme, "I1"));
        _harness.StatementRows.Items.Add(Row(scheme, "I2"));
        _harness.StatementRows.Items.Add(Row(other, "B1"));

        var deleted = await CreateHandler().Handle(new DeleteStatementSchemeCommand(scheme.Id), CancellationToken.None);

        Assert.True(deleted);
        Assert.Equal(other.Id, Assert.Single(_harness.StatementSchemes.Items).Id);
        Assert.Equal("B1", Assert.Single(_harness.StatementRows.Items).Code);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    private static StatementSchemeRow Row(StatementScheme scheme, string code) =>
        new(scheme.Id, 0, new StatementRowDefinition(code, "Label", StatementSchemeRules.Heading, null, [], []));

    private DeleteStatementSchemeCommandHandler CreateHandler() => new(_harness.StatementSchemes, _harness.StatementRows, _harness.UnitOfWork.Object);
}
