// <copyright file="CreateStatementSchemeCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.StatementSchemes;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class CreateStatementSchemeCommandHandlerTests
{
    private readonly LedgerHarness _harness = new();

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_SavesTheSchemeAndItsRowsInOrder()
    {
        var command = new CreateStatementSchemeCommand
        {
            Name = new Optional<string?>("Income"),
            StatementType = new Optional<string?>("income_statement"),
            Description = new Optional<string?>("Layout"),
            Rows = new Optional<IReadOnlyList<StatementSchemeRowInput>?>(
            [
                new StatementSchemeRowInput("H", "Heading", "heading", null, null, null),
                new StatementSchemeRowInput("R1", "Revenue", "accounts", -1, ["3", "4"], null),
                new StatementSchemeRowInput("T", "Total", "subtotal", null, null, [new StatementFormulaOperandInput("R1", 1), new StatementFormulaOperandInput("H", null)]),
            ]),
        };

        var dto = await CreateHandler().Handle(command, CancellationToken.None);

        var scheme = Assert.Single(_harness.StatementSchemes.Items);
        Assert.Equal((scheme.Id, "Income", "income_statement", "Layout", true), (dto.Id, dto.Name, dto.StatementType, dto.Description, dto.IsActive));
        Assert.Equal([0, 1, 2], _harness.StatementRows.Items.Select(r => r.SortOrder));
        Assert.All(_harness.StatementRows.Items, r => Assert.Equal(scheme.Id, r.SchemeId));
        Assert.Equal(["H", "R1", "T"], dto.Rows.Select(r => r.Code));
        Assert.Equal([1, -1, 1], dto.Rows.Select(r => r.Sign));
        Assert.Equal(["3", "4"], dto.Rows[1].AccountPrefixes);
        Assert.Equal([new StatementFormulaOperand("R1", 1), new StatementFormulaOperand("H", null)], dto.Rows[2].Formula);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithoutRows_SavesOnlyTheScheme()
    {
        var command = new CreateStatementSchemeCommand
        {
            Name = new Optional<string?>("Balance"),
            StatementType = new Optional<string?>("balance_sheet"),
        };

        var dto = await CreateHandler().Handle(command, CancellationToken.None);

        Assert.Empty(dto.Rows);
        Assert.Null(dto.Description);
        Assert.Empty(_harness.StatementRows.Items);
    }

    private CreateStatementSchemeCommandHandler CreateHandler() => new(_harness.StatementSchemes, _harness.StatementRows, _harness.UnitOfWork.Object);
}
