// <copyright file="RecurringContractWriterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Contracts;
using FatturaFacile.Domain.RecurringContracts;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.UnitTests.Application.RecurringContracts;

/// <summary>
/// How a contract with its lines and clause is built and changed.
/// </summary>
public sealed class RecurringContractWriterTests
{
    private readonly Mock<IRepository<RecurringContract>> _contracts = new();
    private readonly Mock<IRepository<RecurringContractLine>> _lines = new();
    private readonly Mock<IRepository<ContractIndexationClause>> _clauses = new();
    private readonly List<RecurringContractLine> _addedLines = [];
    private readonly List<ContractIndexationClause> _addedClauses = [];
    private readonly RecurringContractWriter _writer;

    public RecurringContractWriterTests()
    {
        _ = _lines.Setup(r => r.AddAsync(It.IsAny<RecurringContractLine>(), It.IsAny<CancellationToken>()))
            .Callback<RecurringContractLine, CancellationToken>((line, _) => _addedLines.Add(line))
            .Returns(Task.CompletedTask);
        _ = _clauses.Setup(r => r.AddAsync(It.IsAny<ContractIndexationClause>(), It.IsAny<CancellationToken>()))
            .Callback<ContractIndexationClause, CancellationToken>((clause, _) => _addedClauses.Add(clause))
            .Returns(Task.CompletedTask);
        _ = _contracts.Setup(r => r.AddAsync(It.IsAny<RecurringContract>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        _writer = new RecurringContractWriter(_contracts.Object, _lines.Object, _clauses.Object);
    }

    [Fact]
    public async Task Create_AppliesTheDefaultsAndGeneratesANumber()
    {
        var contract = await _writer.CreateAsync(Create(), CancellationToken.None);

        Assert.StartsWith("CTR-", contract.ContractNumber, StringComparison.Ordinal);
        Assert.Equal(12, contract.ContractNumber.Length);
        Assert.Equal(RecurringContractStatuses.Draft, contract.Status);
        Assert.Equal(new DateOnly(2026, 3, 1), contract.NextBillingDate);
        Assert.False(contract.AutoRenew);
        Assert.Equal(30, contract.NoticePeriodDays);
        Assert.False(contract.InvoiceAutoIssue);
        Assert.Equal([0, 7], _addedLines.Select(l => l.SortOrder));
        Assert.Empty(_addedClauses);
    }

    [Fact]
    public async Task Create_KeepsTheValuesItWasGiven_AndAddsTheClauseWithItsDefaults()
    {
        var clause = new IndexationClauseInput(
            Some<string?>("swiss_ipc"),
            Some<decimal?>(104.2m),
            Some<string?>("2026-01"),
            default,
            default,
            Some<decimal?>(0m),
            Some<decimal?>(4m),
            Some<DateOnly?>(new DateOnly(2027, 3, 1)));
        var command = Create() with
        {
            ContractNumber = Some<string?>("CTR-FIXED"),
            Status = Some<string?>("active"),
            NextBillingDate = Some<DateOnly?>(new DateOnly(2026, 4, 1)),
            AutoRenew = Some<bool?>(true),
            NoticePeriodDays = Some<int?>(45),
            InvoiceAutoIssue = Some<bool?>(true),
            IndexationClause = Some<IndexationClauseInput?>(clause),
        };

        var contract = await _writer.CreateAsync(command, CancellationToken.None);

        Assert.Equal("CTR-FIXED", contract.ContractNumber);
        Assert.Equal(RecurringContractStatuses.Active, contract.Status);
        Assert.Equal(new DateOnly(2026, 4, 1), contract.NextBillingDate);
        Assert.True(contract.AutoRenew);
        Assert.Equal(45, contract.NoticePeriodDays);
        var stored = Assert.Single(_addedClauses);
        Assert.Equal(12, stored.AdjustmentFrequencyMonths);
        Assert.Equal(100m, stored.PassThroughPercent);
        Assert.Equal(0m, stored.FloorPercent);
        Assert.Equal(4m, stored.CapPercent);
    }

    [Fact]
    public async Task Apply_ChangesOnlyTheSentFields()
    {
        var contract = Existing();
        var command = new UpdateRecurringContractCommand(contract.Id) { Title = Some<string?>("New title") };

        await _writer.ApplyAsync(contract, command, CancellationToken.None);

        Assert.Equal("New title", contract.Title);
        Assert.Equal("CTR-1", contract.ContractNumber);
        Assert.Equal(RecurringContractTypes.Rental, contract.ContractType);
        Assert.Equal(new DateOnly(2026, 12, 31), contract.EndDate);
        Assert.True(contract.AutoRenew);
        Assert.Equal(6, contract.RenewalPeriodMonths);
        Assert.NotNull(contract.PaymentTermId);
        Assert.Equal("invoice", contract.PaymentMethod);
        _lines.Verify(r => r.Remove(It.IsAny<RecurringContractLine>()), Times.Never);
    }

    [Fact]
    public async Task Apply_ReplacesEveryField_AndClearsTheNullableOnes()
    {
        var contract = Existing();
        var customer = Guid.NewGuid();
        var command = new UpdateRecurringContractCommand(contract.Id)
        {
            CustomerId = Some<Guid?>(customer),
            ContractNumber = Some<string?>("CTR-9"),
            ContractType = Some<string?>("maintenance"),
            Status = Some<string?>("suspended"),
            StartDate = Some<DateOnly?>(new DateOnly(2026, 2, 1)),
            EndDate = Some<DateOnly?>(null),
            BillingFrequency = Some<string?>("custom_days"),
            CustomIntervalDays = Some<int?>(10),
            BillingTiming = Some<string?>("in_arrears"),
            NextBillingDate = Some<DateOnly?>(new DateOnly(2026, 5, 1)),
            AutoRenew = Some<bool?>(false),
            RenewalPeriodMonths = Some<int?>(null),
            NoticePeriodDays = Some<int?>(0),
            Currency = Some<string?>("EUR"),
            PaymentTermId = Some<Guid?>(null),
            PaymentMethod = Some<string?>(null),
            InvoiceAutoIssue = Some<bool?>(false),
            Notes = Some<string?>("note"),
        };

        await _writer.ApplyAsync(contract, command, CancellationToken.None);

        Assert.Equal(customer, contract.CustomerId);
        Assert.Equal("suspended", contract.Status);
        Assert.Null(contract.EndDate);
        Assert.Equal(10, contract.CustomIntervalDays);
        Assert.False(contract.AutoRenew);
        Assert.Null(contract.RenewalPeriodMonths);
        Assert.Equal("EUR", contract.Currency);
        Assert.Null(contract.PaymentTermId);
        Assert.Null(contract.PaymentMethod);
        Assert.False(contract.InvoiceAutoIssue);
        Assert.Equal("note", contract.Notes);
    }

    [Fact]
    public async Task Apply_ReplacesTheLines()
    {
        var contract = Existing();
        var old1 = new RecurringContractLine(contract.Id, "Old 1", 1m, 1m);
        var old2 = new RecurringContractLine(contract.Id, "Old 2", 1m, 1m);
        _ = _lines.Setup(r => r.ListAsync(It.IsAny<Expression<Func<RecurringContractLine, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([old1, old2]);
        var command = new UpdateRecurringContractCommand(contract.Id) { Lines = Some<IReadOnlyList<RecurringContractLineInput>?>([Line("Fresh")]) };

        await _writer.ApplyAsync(contract, command, CancellationToken.None);

        _lines.Verify(r => r.Remove(old1), Times.Once);
        _lines.Verify(r => r.Remove(old2), Times.Once);
        Assert.Equal(["Fresh"], _addedLines.Select(l => l.Description));
    }

    [Fact]
    public async Task Apply_CreatesTheClauseWhenThereIsNone()
    {
        var contract = Existing();
        _ = _clauses.Setup(r => r.ListAsync(It.IsAny<Expression<Func<ContractIndexationClause, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);
        var input = new IndexationClauseInput(
            Some<string?>("istat_foi"),
            Some<decimal?>(100m),
            Some<string?>("2026-01"),
            Some<int?>(6),
            Some<decimal?>(50m),
            default,
            default,
            Some<DateOnly?>(new DateOnly(2026, 7, 1)));

        await _writer.ApplyAsync(contract, new UpdateRecurringContractCommand(contract.Id) { IndexationClause = Some<IndexationClauseInput?>(input) }, CancellationToken.None);

        var stored = Assert.Single(_addedClauses);
        Assert.Equal(6, stored.AdjustmentFrequencyMonths);
        Assert.Equal(50m, stored.PassThroughPercent);
    }

    [Fact]
    public async Task Apply_MergesTheClauseIntoTheActiveOne()
    {
        var contract = Existing();
        var current = new ContractIndexationClause(contract.Id, "istat_foi", 100m, "2026-01", new DateOnly(2027, 1, 1));
        current.SetAdjustment(12, 100m, -2m, 8m);
        _ = _clauses.Setup(r => r.ListAsync(It.IsAny<Expression<Func<ContractIndexationClause, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([current]);
        var input = new IndexationClauseInput(
            default,
            Some<decimal?>(105m),
            default,
            default,
            Some<decimal?>(80m),
            Some<decimal?>(null),
            default,
            default);

        await _writer.ApplyAsync(contract, new UpdateRecurringContractCommand(contract.Id) { IndexationClause = Some<IndexationClauseInput?>(input) }, CancellationToken.None);

        Assert.Empty(_addedClauses);
        Assert.Equal("istat_foi", current.IndexType);
        Assert.Equal(105m, current.BaseIndexValue);
        Assert.Equal(80m, current.PassThroughPercent);
        Assert.Null(current.FloorPercent);
        Assert.Equal(8m, current.CapPercent);
        Assert.Equal(new DateOnly(2027, 1, 1), current.NextAdjustmentDate);
    }

    [Fact]
    public async Task NullArguments_AreRefused()
    {
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _writer.CreateAsync(null!, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _writer.ApplyAsync(null!, new UpdateRecurringContractCommand(Guid.NewGuid()), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _writer.ApplyAsync(Existing(), null!, CancellationToken.None));
    }

    private static Optional<T> Some<T>(T value) => new(value);

    private static RecurringContractLineInput Line(string description, int? sort = null) => new(
        default,
        Some<string?>(description),
        Some<decimal?>(2m),
        Some<decimal?>(10m),
        default,
        default,
        default,
        default,
        sort is null ? default : Some<int?>(sort));

    private static CreateRecurringContractCommand Create() => new()
    {
        CustomerId = Some<Guid?>(Guid.NewGuid()),
        Title = Some<string?>("Maintenance"),
        ContractType = Some<string?>("maintenance"),
        StartDate = Some<DateOnly?>(new DateOnly(2026, 3, 1)),
        BillingFrequency = Some<string?>("quarterly"),
        BillingTiming = Some<string?>("in_arrears"),
        Currency = Some<string?>("EUR"),
        Lines = Some<IReadOnlyList<RecurringContractLineInput>?>([Line("First"), Line("Second", 7)]),
    };

    private static RecurringContract Existing()
    {
        var contract = new RecurringContract(Guid.NewGuid(), "CTR-1", "Old", RecurringContractTypes.Rental, new DateOnly(2026, 1, 1), "CHF");
        contract.SetPayment(Guid.NewGuid(), "invoice", autoIssue: true);
        contract.SetTerm(new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31));
        contract.SetRenewal(autoRenew: true, 6, 10);
        return contract;
    }
}
