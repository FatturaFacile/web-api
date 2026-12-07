// <copyright file="BankReconciliationRule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Banking;

/// <summary>
/// A rule that files the lines of a bank statement that pay no invoice (table "bank_reconciliation_rules"): when every condition
/// the rule names holds, the line is categorised and booked to the ledger account of the rule.
/// </summary>
public sealed class BankReconciliationRule : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The priority a rule has when it names none.
    /// </summary>
    public const int DefaultPriority = 100;

    /// <summary>
    /// The maximum length of the name.
    /// </summary>
    public const int NameMaxLength = 120;

    /// <summary>
    /// The maximum length of a text condition.
    /// </summary>
    public const int TextMaxLength = 140;

    /// <summary>
    /// Initializes a new instance of the <see cref="BankReconciliationRule"/> class.
    /// </summary>
    /// <param name="definition">The content of the rule.</param>
    public BankReconciliationRule(BankRuleDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition);
        Name = string.Empty;
        Category = string.Empty;
        Configure(definition);
    }

    private BankReconciliationRule()
    {
        Name = string.Empty;
        Category = string.Empty;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the name of the rule.
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// Gets the priority: the rule with the lowest number is tried first.
    /// </summary>
    public int Priority { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the rule is applied.
    /// </summary>
    public bool IsActive { get; private set; }

    /// <summary>
    /// Gets the direction the rule applies to, or <see langword="null"/> for both.
    /// </summary>
    public string? Direction { get; private set; }

    /// <summary>
    /// Gets the amount a line must have (within the tolerance).
    /// </summary>
    public decimal? ExpectedAmount { get; private set; }

    /// <summary>
    /// Gets the tolerance around the expected amount.
    /// </summary>
    public decimal AmountTolerance { get; private set; }

    /// <summary>
    /// Gets the smallest amount a line may have.
    /// </summary>
    public decimal? MinAmount { get; private set; }

    /// <summary>
    /// Gets the largest amount a line may have.
    /// </summary>
    public decimal? MaxAmount { get; private set; }

    /// <summary>
    /// Gets the text the reference of a line must contain.
    /// </summary>
    public string? ReferenceContains { get; private set; }

    /// <summary>
    /// Gets the text the description of a line must contain.
    /// </summary>
    public string? DescriptionContains { get; private set; }

    /// <summary>
    /// Gets the IBAN of the counterpart.
    /// </summary>
    public string? CounterpartyIban { get; private set; }

    /// <summary>
    /// Gets the text the name of the counterpart must contain.
    /// </summary>
    public string? CounterpartyNameContains { get; private set; }

    /// <summary>
    /// Gets the category the matching lines are filed under.
    /// </summary>
    public string Category { get; private set; }

    /// <summary>
    /// Gets the code of the ledger account the lines are booked to.
    /// </summary>
    public string? LedgerAccountCode { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Replaces the content of the rule.
    /// </summary>
    /// <param name="definition">The new content.</param>
    public void Configure(BankRuleDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition);
        Name = CatalogText.Required(definition.Name, NameMaxLength, nameof(definition));
        Category = CatalogText.Required(definition.Category, 50, nameof(definition));
        Priority = definition.Priority;
        IsActive = definition.IsActive;
        Direction = CatalogText.Optional(definition.Direction, 10, nameof(definition));
        ExpectedAmount = definition.ExpectedAmount;
        AmountTolerance = definition.AmountTolerance;
        MinAmount = definition.MinAmount;
        MaxAmount = definition.MaxAmount;
        ReferenceContains = CatalogText.Optional(definition.ReferenceContains, TextMaxLength, nameof(definition));
        DescriptionContains = CatalogText.Optional(definition.DescriptionContains, TextMaxLength, nameof(definition));
        CounterpartyIban = CatalogText.Optional(definition.CounterpartyIban, BankAccount.IbanMaxLength + 10, nameof(definition));
        CounterpartyNameContains = CatalogText.Optional(definition.CounterpartyNameContains, TextMaxLength, nameof(definition));
        LedgerAccountCode = CatalogText.Optional(definition.LedgerAccountCode, BankingVocabulary.LedgerAccountCodeMaxLength, nameof(definition));
    }

    /// <summary>
    /// Tells whether the rule applies to a line: it is active and every condition it names holds. A rule that names no condition
    /// applies to every line.
    /// </summary>
    /// <param name="line">The line.</param>
    /// <returns><see langword="true"/> when the rule applies.</returns>
    public bool Matches(BankStatementLine line)
    {
        ArgumentNullException.ThrowIfNull(line);
        return IsActive && PartiesFit(line) && AmountFits(line.Amount);
    }

    private static bool Contains(string? value, string? needle) =>
        needle is null || value?.Contains(needle, StringComparison.OrdinalIgnoreCase) == true;

    private bool PartiesFit(BankStatementLine line) => DirectionFits(line) && TextFits(line) && IbanFits(line);

    private bool DirectionFits(BankStatementLine line) =>
        Direction is null || string.Equals(Direction, line.Direction, StringComparison.Ordinal);

    private bool TextFits(BankStatementLine line) =>
        Contains(line.Reference ?? line.QrReference, ReferenceContains)
        && Contains(line.Description, DescriptionContains)
        && Contains(line.CounterpartName, CounterpartyNameContains);

    private bool IbanFits(BankStatementLine line) =>
        CounterpartyIban is null
        || string.Equals(IbanChecks.Normalize(CounterpartyIban), IbanChecks.Normalize(line.CounterpartIban), StringComparison.Ordinal);

    private bool AmountFits(decimal amount) => ExpectedFits(amount) && MinFits(amount) && MaxFits(amount);

    private bool ExpectedFits(decimal amount) => ExpectedAmount is not { } expected || Math.Abs(amount - expected) <= AmountTolerance;

    private bool MinFits(decimal amount) => MinAmount is not { } min || amount >= min;

    private bool MaxFits(decimal amount) => MaxAmount is not { } max || amount <= max;
}
