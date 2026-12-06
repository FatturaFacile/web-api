// <copyright file="PriceList.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Catalog;

/// <summary>
/// A sales price list of a tenant (table "price_lists"): validity window, channel, rounding and an optional parent list
/// the prices fall back to with a percentage adjustment.
/// </summary>
/// <param name="name">The name (trimmed, at most <see cref="PriceList.NameMaxLength"/> characters).</param>
/// <param name="currency">The ISO 4217 currency code (three letters).</param>
public sealed class PriceList(string name, string currency) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the name.
    /// </summary>
    public const int NameMaxLength = 100;

    /// <summary>
    /// The maximum length of the code.
    /// </summary>
    public const int CodeMaxLength = 40;

    /// <summary>
    /// The smallest priority.
    /// </summary>
    public const int MinPriority = -1000;

    /// <summary>
    /// The largest priority.
    /// </summary>
    public const int MaxPriority = 1000;

    /// <summary>
    /// The smallest price adjustment, in percent.
    /// </summary>
    public const decimal MinAdjustmentPercent = -100m;

    /// <summary>
    /// The largest price adjustment, in percent.
    /// </summary>
    public const decimal MaxAdjustmentPercent = 1000m;

    /// <summary>
    /// The code of an invalid validity window.
    /// </summary>
    public const string InvalidValidityCode = "price_list_invalid_validity";

    /// <summary>
    /// The code of a list made its own parent.
    /// </summary>
    public const string SelfParentCode = "price_list_self_parent";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the name, unique per tenant.
    /// </summary>
    public string Name { get; private set; } = CatalogText.Required(name, NameMaxLength, nameof(name));

    /// <summary>
    /// Gets the ISO 4217 currency code.
    /// </summary>
    public string Currency { get; private set; } = NormalizeCurrency(currency);

    /// <summary>
    /// Gets a value indicating whether this is a default list.
    /// </summary>
    public bool IsDefault { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the list is enabled.
    /// </summary>
    public bool IsActive { get; private set; } = true;

    /// <summary>
    /// Gets the first day of validity, when limited.
    /// </summary>
    public DateOnly? ValidFrom { get; private set; }

    /// <summary>
    /// Gets the last day of validity, when limited.
    /// </summary>
    public DateOnly? ValidTo { get; private set; }

    /// <summary>
    /// Gets the parent list the prices fall back to, when any.
    /// </summary>
    public Guid? ParentPriceListId { get; private set; }

    /// <summary>
    /// Gets the percentage added to the parent prices (-100 to 1000), when any.
    /// </summary>
    public decimal? PriceAdjustmentPercent { get; private set; }

    /// <summary>
    /// Gets the code, unique per tenant, when any.
    /// </summary>
    public string? Code { get; private set; }

    /// <summary>
    /// Gets the sales channel (see <see cref="PriceListChannels"/>).
    /// </summary>
    public string Channel { get; private set; } = PriceListChannels.Default;

    /// <summary>
    /// Gets the rounding mode (see <see cref="PriceRoundingModes"/>).
    /// </summary>
    public string RoundingMode { get; private set; } = PriceRoundingModes.None;

    /// <summary>
    /// Gets the priority; the highest wins between lists that both apply.
    /// </summary>
    public int Priority { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Renames the list.
    /// </summary>
    /// <param name="name">The new name.</param>
    public void Rename(string name) => Name = CatalogText.Required(name, NameMaxLength, nameof(name));

    /// <summary>
    /// Changes the currency.
    /// </summary>
    /// <param name="currency">The ISO 4217 code.</param>
    public void ChangeCurrency(string currency) => Currency = NormalizeCurrency(currency);

    /// <summary>
    /// Marks the list as a default list or not.
    /// </summary>
    /// <param name="isDefault">The new state.</param>
    public void SetDefault(bool isDefault) => IsDefault = isDefault;

    /// <summary>
    /// Enables or disables the list.
    /// </summary>
    /// <param name="isActive">The new state.</param>
    public void SetActive(bool isActive) => IsActive = isActive;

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
            throw new BusinessRuleViolationException(InvalidValidityCode, "The validity of a price list cannot end before it starts.");
        }

        ValidFrom = validFrom;
        ValidTo = validTo;
    }

    /// <summary>
    /// Sets the parent list and the adjustment applied to its prices.
    /// </summary>
    /// <param name="parentId">The parent list, or <see langword="null"/>.</param>
    /// <param name="adjustmentPercent">The adjustment in percent (-100 to 1000), or <see langword="null"/>.</param>
    /// <exception cref="BusinessRuleViolationException">The list would become its own parent.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The adjustment is out of range.</exception>
    public void SetParent(Guid? parentId, decimal? adjustmentPercent)
    {
        if (parentId == Id)
        {
            throw new BusinessRuleViolationException(SelfParentCode, "A price list cannot be its own parent.");
        }

        if (adjustmentPercent is < MinAdjustmentPercent or > MaxAdjustmentPercent)
        {
            throw new ArgumentOutOfRangeException(nameof(adjustmentPercent), adjustmentPercent, "The adjustment must be between -100 and 1000.");
        }

        ParentPriceListId = parentId;
        PriceAdjustmentPercent = adjustmentPercent;
    }

    /// <summary>
    /// Sets the code.
    /// </summary>
    /// <param name="code">The code, or <see langword="null"/>.</param>
    public void SetCode(string? code) => Code = CatalogText.Optional(code, CodeMaxLength, nameof(code));

    /// <summary>
    /// Sets the channel; a missing value restores the default channel.
    /// </summary>
    /// <param name="channel">The channel, or <see langword="null"/>.</param>
    /// <exception cref="ArgumentOutOfRangeException">The channel is not supported.</exception>
    public void SetChannel(string? channel)
    {
        var value = channel ?? PriceListChannels.Default;
        Channel = PriceListChannels.IsValid(value) ? value : throw new ArgumentOutOfRangeException(nameof(channel), channel, "Unknown price list channel.");
    }

    /// <summary>
    /// Sets the rounding mode; a missing value restores "NONE".
    /// </summary>
    /// <param name="mode">The mode, or <see langword="null"/>.</param>
    /// <exception cref="ArgumentOutOfRangeException">The mode is not supported.</exception>
    public void SetRoundingMode(string? mode)
    {
        var value = mode ?? PriceRoundingModes.None;
        RoundingMode = PriceRoundingModes.IsValid(value) ? value : throw new ArgumentOutOfRangeException(nameof(mode), mode, "Unknown rounding mode.");
    }

    /// <summary>
    /// Sets the priority; a missing value restores 0.
    /// </summary>
    /// <param name="priority">The priority (-1000 to 1000), or <see langword="null"/>.</param>
    /// <exception cref="ArgumentOutOfRangeException">The priority is out of range.</exception>
    public void SetPriority(int? priority)
    {
        var value = priority ?? 0;
        if (value is < MinPriority or > MaxPriority)
        {
            throw new ArgumentOutOfRangeException(nameof(priority), priority, "The priority must be between -1000 and 1000.");
        }

        Priority = value;
    }

    /// <summary>
    /// Determines whether the list can be used on a date: enabled and inside its validity window.
    /// </summary>
    /// <param name="date">The date.</param>
    /// <returns><see langword="true"/> when usable.</returns>
    public bool AppliesOn(DateOnly date) => IsActive && StartedBy(date) && !EndedBefore(date);

    private static string NormalizeCurrency(string currency)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(currency);
        var trimmed = currency.Trim();
        return trimmed.Length == 3
            ? trimmed
            : throw new ArgumentOutOfRangeException(nameof(currency), currency, "The currency must have exactly three characters.");
    }

    private bool StartedBy(DateOnly date) => ValidFrom is null || ValidFrom <= date;

    private bool EndedBefore(DateOnly date) => ValidTo is not null && ValidTo < date;
}
