// <copyright file="BillsPortfolioErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.BillsPortfolio.Common;

/// <summary>
/// The business errors of the bills and checks portfolio, worded like the Laravel "PortfolioException" messages.
/// </summary>
public static class BillsPortfolioErrors
{
    /// <summary>Gets the error of a missing effect.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException EffectNotFound() => new("bills_portfolio_effect_not_found", "Effect not found.", parameters: null);

    /// <summary>Gets the error of a change to an effect that left the vault.</summary>
    /// <param name="status">The status of the effect.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException EffectNotEditable(string status) =>
        new("bills_portfolio_effect_not_editable", "status", "The effect has left the vault and cannot be changed.", Parameters(("status", status)));

    /// <summary>Gets the error of a receivable effect without a valid customer.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException CustomerRequired() => new("bills_portfolio_customer_required", "customer_id", "A receivable effect needs a customer.");

    /// <summary>Gets the error of a payable bill without a valid supplier.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException SupplierRequired() => new("bills_portfolio_supplier_required", "supplier_id", "A supplier is required.");

    /// <summary>Gets the error of a number already used by an effect of the same type.</summary>
    /// <param name="number">The number.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException DuplicateNumber(string number) =>
        new("bills_portfolio_duplicate_effect_number", "effect_number", $"An effect of the same type with number {number} already exists.", Parameters(("number", number)));

    /// <summary>Gets the error of a schedule item listed twice.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException DuplicateAllocation() =>
        new("bills_portfolio_duplicate_allocation", "allocations", "The same schedule item is listed more than once.");

    /// <summary>Gets the error of an installment that cannot be covered.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException InstallmentNotOpen() =>
        new("bills_portfolio_installment_not_open", "allocations", "The installment is not open or is already covered by another effect.");

    /// <summary>Gets the error of an installment of another customer.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException InstallmentCustomerMismatch() =>
        new("bills_portfolio_installment_customer_mismatch", "allocations", "The installment belongs to another customer.");

    /// <summary>Gets the error of an installment in another currency.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException InstallmentCurrencyMismatch() =>
        new("bills_portfolio_installment_currency_mismatch", "allocations", "The installment has a different currency than the effect.");

    /// <summary>Gets the error of an amount above what is open.</summary>
    /// <param name="open">What is open.</param>
    /// <param name="requested">What was asked.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException AboveOpen(decimal open, decimal requested) =>
        new("bills_portfolio_allocation_exceeds_open", "allocations", "The amount exceeds the open balance.", Parameters(("open", Money(open)), ("requested", Money(requested))));

    /// <summary>Gets the error of allocations above the amount of the effect.</summary>
    /// <param name="effect">The amount of the effect.</param>
    /// <param name="allocated">The sum of the allocations.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException AboveEffect(decimal effect, decimal allocated) =>
        new("bills_portfolio_allocation_exceeds_effect", "allocations", "The covered items exceed the amount of the effect.", Parameters(("effect", Money(effect)), ("allocated", Money(allocated))));

    /// <summary>Gets the error of a missing supplier open item.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException OpenItemNotFound() => new("bills_portfolio_open_item_not_found", "Supplier open item not found.", parameters: null);

    /// <summary>Gets the error of an open item of another supplier.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException OpenItemSupplierMismatch() =>
        new("bills_portfolio_open_item_supplier_mismatch", "allocations", "The open item belongs to another supplier.");

    /// <summary>Gets the error of an open item that cannot be paid.</summary>
    /// <param name="status">The status of the item.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException OpenItemNotPayable(string status) =>
        new("bills_portfolio_open_item_not_payable", "allocations", "The open item cannot be paid.", Parameters(("status", status)));

    /// <summary>Gets the error of an open item in another currency than the effect.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException OpenItemCurrencyMismatch() =>
        new("bills_portfolio_open_item_currency_mismatch", "allocations", "The open item has a different currency than the effect.");

    /// <summary>Gets the error of a missing stamp rule.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException StampRuleNotFound() => new("bills_portfolio_stamp_rule_not_found", "Stamp duty rule not found.", parameters: null);

    /// <summary>Gets the error of a change to a global rule.</summary>
    /// <returns>The error.</returns>
    public static ForbiddenAccessException GlobalRuleReadOnly() => new("bills_portfolio_global_rule_read_only", "The default rule is read-only: create a company rule.");

    /// <summary>Gets the error of an unknown posting role.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException UnknownRole() => new("bills_portfolio_unknown_account_role", "Unknown accounting role.", parameters: null);

    private static string Money(decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture);

    private static Dictionary<string, object?> Parameters(params (string Name, object? Value)[] values) =>
        values.ToDictionary(v => v.Name, v => v.Value, StringComparer.Ordinal);
}
