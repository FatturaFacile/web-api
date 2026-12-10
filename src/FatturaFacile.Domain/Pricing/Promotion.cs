// <copyright file="Promotion.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Pricing;

/// <summary>
/// A time-bounded promotion whose reward is described by its type-specific rules (table "promotions").
/// </summary>
/// <param name="code">The code, unique in the company.</param>
/// <param name="name">The name.</param>
/// <param name="type">The type (see <see cref="PromotionTypes"/>).</param>
/// <param name="rules">The rules, a JSON document.</param>
public sealed class Promotion(string code, string name, string type, string rules) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The maximum length of the code.</summary>
    public const int CodeMaxLength = 40;

    /// <summary>The maximum length of the name.</summary>
    public const int NameMaxLength = 160;

    /// <summary>The code of a validity that ends before it starts.</summary>
    public const string InvalidValidityCode = "promotion_invalid_validity";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the code.</summary>
    public string Code { get; private set; } = CatalogText.Required(code, CodeMaxLength, nameof(code));

    /// <summary>Gets the name.</summary>
    public string Name { get; private set; } = CatalogText.Required(name, NameMaxLength, nameof(name));

    /// <summary>Gets the type (see <see cref="PromotionTypes"/>).</summary>
    public string Type { get; private set; } = RequireType(type);

    /// <summary>Gets the rules as a JSON document.</summary>
    public string Rules { get; private set; } = RequireRules(rules);

    /// <summary>Gets the first day of the promotion.</summary>
    public DateOnly? ValidFrom { get; private set; }

    /// <summary>Gets the last day of the promotion.</summary>
    public DateOnly? ValidTo { get; private set; }

    /// <summary>Gets a value indicating whether the promotion combines with the others.</summary>
    public bool IsStackable { get; private set; }

    /// <summary>Gets a value indicating whether the promotion is in force.</summary>
    public bool IsActive { get; private set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Renames the promotion.
    /// </summary>
    /// <param name="newCode">The code.</param>
    /// <param name="newName">The name.</param>
    public void Describe(string newCode, string newName)
    {
        Code = CatalogText.Required(newCode, CodeMaxLength, nameof(newCode));
        Name = CatalogText.Required(newName, NameMaxLength, nameof(newName));
    }

    /// <summary>
    /// Sets the type and the rules.
    /// </summary>
    /// <param name="newType">The type.</param>
    /// <param name="newRules">The rules as JSON.</param>
    public void SetReward(string newType, string newRules)
    {
        Type = RequireType(newType);
        Rules = RequireRules(newRules);
    }

    /// <summary>
    /// Sets how the promotion combines and whether it is in force.
    /// </summary>
    /// <param name="stackable">Whether it combines with the others.</param>
    /// <param name="active">Whether it is in force.</param>
    public void SetFlags(bool stackable, bool active)
    {
        IsStackable = stackable;
        IsActive = active;
    }

    /// <summary>
    /// Sets the validity window; the end cannot precede the start.
    /// </summary>
    /// <param name="validFrom">The first day, or <see langword="null"/>.</param>
    /// <param name="validTo">The last day, or <see langword="null"/>.</param>
    /// <exception cref="BusinessRuleViolationException">The end precedes the start.</exception>
    public void SetValidity(DateOnly? validFrom, DateOnly? validTo)
    {
        if (validFrom is not null && validTo is not null && validTo < validFrom)
        {
            throw new BusinessRuleViolationException(InvalidValidityCode, "The validity of a promotion cannot end before it starts.");
        }

        ValidFrom = validFrom;
        ValidTo = validTo;
    }

    /// <summary>
    /// Determines whether the promotion applies on a day.
    /// </summary>
    /// <param name="day">The day.</param>
    /// <returns><see langword="true"/> when active and inside its window.</returns>
    public bool IsValidOn(DateOnly day)
    {
        var started = ValidFrom is null || day >= ValidFrom;
        var notEnded = ValidTo is null || day <= ValidTo;
        return IsActive && started && notEnded;
    }

    private static string RequireType(string value) =>
        PromotionTypes.IsValid(value) ? value : throw new ArgumentOutOfRangeException(nameof(value), value, "Unknown promotion type.");

    private static string RequireRules(string value) =>
        string.IsNullOrWhiteSpace(value) ? throw new ArgumentException("The rules are required.", nameof(value)) : value;
}
