// <copyright file="RecurringContractValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using FatturaFacile.Application.Catalog.PriceLists;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Contracts;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.RecurringContracts;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.UnitTests.Application.RecurringContracts;

/// <summary>
/// The field rules of a created or changed recurring contract.
/// </summary>
public sealed class RecurringContractValidatorTests
{
    private readonly Mock<IRepository<Contact>> _contacts = new();
    private readonly Mock<IRepository<PaymentTerm>> _terms = new();
    private readonly Mock<IRepository<RecurringContract>> _contracts = new();
    private readonly Mock<IProductLookup> _products = new();
    private readonly CreateRecurringContractCommandValidator _create;
    private readonly UpdateRecurringContractCommandValidator _update;

    public RecurringContractValidatorTests()
    {
        SetExists(_contacts, exists: true);
        SetExists(_terms, exists: true);
        SetExists(_contracts, exists: false);
        _ = _products.Setup(p => p.ExistsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);
        _create = new CreateRecurringContractCommandValidator(_contacts.Object, _terms.Object, _contracts.Object, _products.Object);
        _update = new UpdateRecurringContractCommandValidator(_contacts.Object, _terms.Object, _contracts.Object, _products.Object);
    }

    [Fact]
    public async Task Create_AcceptsACompleteContract()
    {
        var result = await _create.ValidateAsync(ValidCreate() with { IndexationClause = Some<IndexationClauseInput?>(ValidClause()) });

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Create_RequiresTheMandatoryFields()
    {
        var result = await _create.ValidateAsync(new CreateRecurringContractCommand());

        foreach (var field in new[] { "customer_id", "title", "contract_type", "start_date", "billing_frequency", "billing_timing", "currency", "lines" })
        {
            Assert.True(Has(result, field), field);
        }
    }

    [Fact]
    public async Task Update_RequiresNothingButRefusesNullsOfRequiredFields()
    {
        var empty = await _update.ValidateAsync(new UpdateRecurringContractCommand(Guid.NewGuid()));
        var nulls = await _update.ValidateAsync(new UpdateRecurringContractCommand(Guid.NewGuid())
        {
            Title = Some<string?>(null),
            ContractNumber = Some<string?>(null),
            Currency = Some<string?>(null),
        });

        Assert.True(empty.IsValid);
        Assert.True(Has(nulls, "title") && Has(nulls, "contract_number") && Has(nulls, "currency"));
    }

    [Fact]
    public async Task Create_ChecksTextsListsAndNumbers()
    {
        var command = ValidCreate() with
        {
            Title = Some<string?>(new string('t', 256)),
            ContractNumber = Some<string?>(new string('n', 65)),
            ContractType = Some<string?>("bogus"),
            Status = Some<string?>("bogus"),
            BillingFrequency = Some<string?>("weekly"),
            BillingTiming = Some<string?>("whenever"),
            Currency = Some<string?>("USD"),
            CustomIntervalDays = Some<int?>(0),
            RenewalPeriodMonths = Some<int?>(0),
            NoticePeriodDays = Some<int?>(-1),
            PaymentMethod = Some<string?>(new string('p', 65)),
        };

        var result = await _create.ValidateAsync(command);

        foreach (var field in new[] { "title", "contract_number", "contract_type", "status", "billing_frequency", "billing_timing", "currency", "custom_interval_days", "renewal_period_months", "notice_period_days", "payment_method" })
        {
            Assert.True(Has(result, field), field);
        }
    }

    [Fact]
    public async Task Create_ChecksTheDatesAndTheCustomCycle()
    {
        var command = ValidCreate() with
        {
            EndDate = Some<DateOnly?>(new DateOnly(2025, 12, 31)),
            BillingFrequency = Some<string?>("custom_days"),
        };

        var result = await _create.ValidateAsync(command);
        var withDays = await _create.ValidateAsync(command with { CustomIntervalDays = Some<int?>(14), EndDate = Some<DateOnly?>(new DateOnly(2026, 1, 1)) });

        Assert.True(Has(result, "end_date") && Has(result, "custom_interval_days"));
        Assert.True(withDays.IsValid);
    }

    [Fact]
    public async Task Create_RefusesUnknownCustomerTermAndDuplicateNumber()
    {
        SetExists(_contacts, exists: false);
        SetExists(_terms, exists: false);
        SetExists(_contracts, exists: true);
        var command = ValidCreate() with
        {
            PaymentTermId = Some<Guid?>(Guid.NewGuid()),
            ContractNumber = Some<string?>("CTR-1"),
        };

        var result = await _create.ValidateAsync(command);

        Assert.True(Has(result, "customer_id") && Has(result, "payment_term_id") && Has(result, "contract_number"));
    }

    [Fact]
    public async Task Update_LetsAContractKeepItsOwnNumber()
    {
        var id = Guid.NewGuid();
        var result = await _update.ValidateAsync(new UpdateRecurringContractCommand(id) { ContractNumber = Some<string?>("CTR-1") });

        Assert.True(result.IsValid);
        _contracts.Verify(r => r.AnyAsync(It.IsAny<Expression<Func<RecurringContract, bool>>>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Lines_AreRequiredOnCreateAndCheckedWhenSent()
    {
        var none = await _create.ValidateAsync(ValidCreate() with { Lines = Some<IReadOnlyList<RecurringContractLineInput>?>([]) });
        var broken = new RecurringContractLineInput(
            Some<Guid?>(Guid.NewGuid()),
            default,
            Some<decimal?>(0m),
            Some<decimal?>(-1m),
            Some<decimal?>(101m),
            default,
            Some<decimal?>(-5m),
            Some<string?>("bogus"),
            Some<int?>(-1));
        _ = _products.Setup(p => p.ExistsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);

        var result = await _update.ValidateAsync(new UpdateRecurringContractCommand(Guid.NewGuid()) { Lines = Some<IReadOnlyList<RecurringContractLineInput>?>([broken]) });

        Assert.True(Has(none, "lines"));
        foreach (var field in new[] { "description", "quantity", "unit_price", "discount_percent", "tax_rate", "proration_mode", "sort_order", "product_id" })
        {
            Assert.True(Has(result, "lines.0." + field), field);
        }
    }

    [Fact]
    public async Task Clause_IsCheckedWhenSent()
    {
        var broken = new IndexationClauseInput(
            Some<string?>("cpi"),
            Some<decimal?>(0m),
            Some<string?>("2026/01"),
            Some<int?>(0),
            Some<decimal?>(120m),
            default,
            default,
            default);

        var result = await _update.ValidateAsync(new UpdateRecurringContractCommand(Guid.NewGuid()) { IndexationClause = Some<IndexationClauseInput?>(broken) });
        var empty = await _update.ValidateAsync(new UpdateRecurringContractCommand(Guid.NewGuid()) { IndexationClause = Some<IndexationClauseInput?>(null) });

        foreach (var field in new[] { "index_type", "base_index_value", "base_index_period", "adjustment_frequency_months", "pass_through_percent", "next_adjustment_date" })
        {
            Assert.True(Has(result, "indexation_clause." + field), field);
        }

        Assert.True(empty.IsValid);
    }

    private static void SetExists<T>(Mock<IRepository<T>> repository, bool exists)
        where T : class, FatturaFacile.Domain.Primitives.IEntity =>
        repository.Setup(r => r.AnyAsync(It.IsAny<Expression<Func<T, bool>>>(), It.IsAny<CancellationToken>())).ReturnsAsync(exists);

    private static Optional<T> Some<T>(T value) => new(value);

    private static RecurringContractLineInput ValidLine() => new(
        default,
        Some<string?>("Support"),
        Some<decimal?>(2m),
        Some<decimal?>(10m),
        default,
        default,
        default,
        default,
        default);

    private static IndexationClauseInput ValidClause() => new(
        Some<string?>("istat_foi"),
        Some<decimal?>(100m),
        Some<string?>("2026-01"),
        default,
        default,
        default,
        default,
        Some<DateOnly?>(new DateOnly(2027, 1, 1)));

    private static CreateRecurringContractCommand ValidCreate() => new()
    {
        CustomerId = Some<Guid?>(Guid.NewGuid()),
        Title = Some<string?>("Maintenance"),
        ContractType = Some<string?>("maintenance"),
        StartDate = Some<DateOnly?>(new DateOnly(2026, 1, 1)),
        BillingFrequency = Some<string?>("monthly"),
        BillingTiming = Some<string?>("in_advance"),
        Currency = Some<string?>("CHF"),
        Lines = Some<IReadOnlyList<RecurringContractLineInput>?>([ValidLine()]),
    };

    private static bool Has(FluentValidation.Results.ValidationResult result, string field) =>
        result.Errors.Exists(e => string.Equals(e.PropertyName, field, StringComparison.Ordinal));
}
