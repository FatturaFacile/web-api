// <copyright file="CreditRequestValidatorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Receivables.Credit;
using FatturaFacile.Domain.Crm;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Sales.Receivables.Credit;

public sealed class CreditRequestValidatorsTests
{
    private readonly InMemoryRepository<Contact> _contacts = new();
    private readonly Contact _contact = new(ContactTypes.Customer, "CH");
    private readonly SalesOrderHarness _sales = new();

    public CreditRequestValidatorsTests()
    {
        _contacts.Items.Add(_contact);
    }

    [Fact]
    public async Task UpdateLimit_WithACustomerAndALimit_IsValid()
    {
        Assert.True((await UpdateLimit(_contact.Id, 0m)).IsValid);
        Assert.True((await UpdateLimit(_contact.Id, CreditWireValues.MaxAmount)).IsValid);
        Assert.True((await UpdateLimit(_contact.Id, 12.34m)).IsValid);
    }

    [Fact]
    public async Task UpdateLimit_WithoutFields_ReportsBoth() =>
        Assert.Equal(["credit_limit", "customer_id"], Fields(await new UpdateCustomerCreditLimitCommandValidator(_contacts).ValidateAsync(new UpdateCustomerCreditLimitCommand())));

    [Fact]
    public async Task UpdateLimit_RefusesAnUnknownCustomer() =>
        Assert.Equal(["customer_id"], Fields(await UpdateLimit(Guid.NewGuid(), 10m)));

    [Fact]
    public async Task UpdateLimit_ChecksTheAmount()
    {
        Assert.Equal(["credit_limit"], Fields(await UpdateLimit(_contact.Id, -1m)));
        Assert.Equal(["credit_limit"], Fields(await UpdateLimit(_contact.Id, CreditWireValues.MaxAmount + 1m)));
        Assert.Equal(["credit_limit"], Fields(await UpdateLimit(_contact.Id, 1.005m)));
    }

    [Fact]
    public void ReleaseHold_LimitsTheNotes()
    {
        var validator = new ReleaseCustomerHoldCommandValidator();

        Assert.True(validator.Validate(new ReleaseCustomerHoldCommand(Guid.NewGuid())).IsValid);
        Assert.True(validator.Validate(new ReleaseCustomerHoldCommand(Guid.NewGuid()) { Notes = Set<string?>(null) }).IsValid);
        Assert.True(validator.Validate(new ReleaseCustomerHoldCommand(Guid.NewGuid()) { Notes = Set<string?>(new string('n', 2000)) }).IsValid);
        Assert.Equal(["notes"], Fields(validator.Validate(new ReleaseCustomerHoldCommand(Guid.NewGuid()) { Notes = Set<string?>(new string('n', 2001)) })));
    }

    [Fact]
    public void RevokeOverride_LimitsTheReason()
    {
        var validator = new RevokeCreditOverrideCommandValidator();

        Assert.True(validator.Validate(new RevokeCreditOverrideCommand(Guid.NewGuid())).IsValid);
        Assert.True(validator.Validate(new RevokeCreditOverrideCommand(Guid.NewGuid()) { Reason = Set<string?>(null) }).IsValid);
        Assert.Equal(["reason"], Fields(validator.Validate(new RevokeCreditOverrideCommand(Guid.NewGuid()) { Reason = Set<string?>(new string('r', 2001)) })));
    }

    [Fact]
    public void GrantOverride_WithAScopeAndAReason_IsValid()
    {
        Assert.True(Grant(new GrantCreditOverrideCommand(Guid.NewGuid()) { Scope = Set<string?>("order"), Reason = Set<string?>("Key account") }).IsValid);
        Assert.True(Grant(new GrantCreditOverrideCommand(Guid.NewGuid()) { Scope = Set<string?>("all"), Reason = Set<string?>("abcde"), ExpiresAt = Set<DateTime?>(null) }).IsValid);
        Assert.True(Grant(new GrantCreditOverrideCommand(Guid.NewGuid()) { Scope = Set<string?>("delivery_note"), Reason = Set<string?>(new string('r', 2000)), ExpiresAt = Set<DateTime?>(_sales.Clock.Object.UtcNow.AddMinutes(1)) }).IsValid);
    }

    [Fact]
    public void GrantOverride_WithoutFields_ReportsTheRequiredOnes() =>
        Assert.Equal(["reason", "scope"], Fields(Grant(new GrantCreditOverrideCommand(Guid.NewGuid()))));

    [Fact]
    public void GrantOverride_SendingNull_ReportsTheRequiredOnes() =>
        Assert.Equal(["reason", "scope"], Fields(Grant(new GrantCreditOverrideCommand(Guid.NewGuid()) { Scope = Set<string?>(null), Reason = Set<string?>(null) })));

    [Fact]
    public void GrantOverride_ChecksTheScopeTheReasonAndTheExpiry()
    {
        var valid = new GrantCreditOverrideCommand(Guid.NewGuid()) { Scope = Set<string?>("order"), Reason = Set<string?>("Key account") };

        Assert.Equal(["scope"], Fields(Grant(valid with { Scope = Set<string?>("bogus") })));
        Assert.Equal(["reason"], Fields(Grant(valid with { Reason = Set<string?>("abcd") })));
        Assert.Equal(["reason"], Fields(Grant(valid with { Reason = Set<string?>(new string('r', 2001)) })));
        Assert.Equal(["expires_at"], Fields(Grant(valid with { ExpiresAt = Set<DateTime?>(_sales.Clock.Object.UtcNow) })));
        Assert.Equal(["expires_at"], Fields(Grant(valid with { ExpiresAt = Set<DateTime?>(_sales.Clock.Object.UtcNow.AddDays(-1)) })));
    }

    [Fact]
    public async Task Check_WithACustomer_IsValid()
    {
        Assert.True((await Check(new CheckCreditQuery(_contact.Id, Scope: null, Amount: null))).IsValid);
        Assert.True((await Check(new CheckCreditQuery(_contact.Id, "order", "0"))).IsValid);
        Assert.True((await Check(new CheckCreditQuery(_contact.Id, "delivery_note", "9999999999999"))).IsValid);
        Assert.True((await Check(new CheckCreditQuery(_contact.Id, " ", " "))).IsValid);
        Assert.True((await Check(new CheckCreditQuery(_contact.Id, "order", "12.345"))).IsValid);
    }

    [Fact]
    public async Task Check_WithoutACustomer_IsRefused()
    {
        Assert.Equal(["customer_id"], Fields(await Check(new CheckCreditQuery(CustomerId: null, Scope: null, Amount: null))));
        Assert.Equal(["customer_id"], Fields(await Check(new CheckCreditQuery(Guid.Empty, Scope: null, Amount: null))));
        Assert.Equal(["customer_id"], Fields(await Check(new CheckCreditQuery(Guid.NewGuid(), Scope: null, Amount: null))));
    }

    [Fact]
    public async Task Check_RefusesABadScope()
    {
        Assert.Equal(["scope"], Fields(await Check(new CheckCreditQuery(_contact.Id, "all", Amount: null))));
        Assert.Equal(["scope"], Fields(await Check(new CheckCreditQuery(_contact.Id, "bogus", Amount: null))));
    }

    [Fact]
    public async Task Check_RefusesABadAmount()
    {
        Assert.Equal(["amount"], Fields(await Check(new CheckCreditQuery(_contact.Id, Scope: null, "abc"))));
        Assert.Equal(["amount"], Fields(await Check(new CheckCreditQuery(_contact.Id, Scope: null, "-1"))));
        Assert.Equal(["amount"], Fields(await Check(new CheckCreditQuery(_contact.Id, Scope: null, "10000000000000"))));
    }

    [Fact]
    public void TryParseAmount_ReadsTheInvariantCulture()
    {
        Assert.True(CheckCreditQueryValidator.TryParseAmount("1250.50", out var amount));
        Assert.Equal(1250.50m, amount);
        Assert.False(CheckCreditQueryValidator.TryParseAmount("1,250.50", out _));
        Assert.False(CheckCreditQueryValidator.TryParseAmount(null, out _));
    }

    private static Optional<T> Set<T>(T value) => new(value);

    private static List<string> Fields(ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    private Task<ValidationResult> UpdateLimit(Guid customer, decimal limit) =>
        new UpdateCustomerCreditLimitCommandValidator(_contacts).ValidateAsync(new UpdateCustomerCreditLimitCommand { CustomerId = Set<Guid?>(customer), CreditLimit = Set<decimal?>(limit) });

    private ValidationResult Grant(GrantCreditOverrideCommand command) =>
        new GrantCreditOverrideCommandValidator(_sales.Clock.Object).Validate(command);

    private Task<ValidationResult> Check(CheckCreditQuery query) =>
        new CheckCreditQueryValidator(_contacts).ValidateAsync(query);
}
