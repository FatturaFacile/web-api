// <copyright file="FiscalParameter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AgentCommissions;

/// <summary>
/// A configurable fiscal parameter of the agent commissions (table "agc_fiscal_parameters"). Rows without tenant are the statutory
/// defaults; a tenant overrides any of them with a row of its own.
/// </summary>
public sealed class FiscalParameter : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <summary>Lowest year of a parameter.</summary>
    public const int MinYear = 2000;

    /// <summary>Highest year of a parameter.</summary>
    public const int MaxYear = 2100;

    /// <summary>Longest translation key.</summary>
    public const int LabelKeyMaxLength = 120;

    /// <summary>
    /// Initializes a new instance of the <see cref="FiscalParameter"/> class.
    /// </summary>
    /// <param name="code">The code, one of <see cref="FiscalParameterCodes"/>.</param>
    /// <param name="mandateType">The Enasarco mandate it applies to, or <see langword="null"/> for any.</param>
    /// <param name="year">The first year it applies to, or <see langword="null"/> for every year.</param>
    public FiscalParameter(string code, string? mandateType, int? year)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);
        Code = code;
        MandateType = mandateType;
        Year = year;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the code.</summary>
    public string Code { get; }

    /// <summary>Gets the mandate the parameter applies to, or <see langword="null"/> for any.</summary>
    public string? MandateType { get; }

    /// <summary>Gets the first year the parameter applies to: the latest year not after the requested one wins.</summary>
    public int? Year { get; }

    /// <summary>Gets the numeric value.</summary>
    public decimal? Value { get; private set; }

    /// <summary>Gets the structured value (the FIRR brackets).</summary>
    public JsonElement? Payload { get; private set; }

    /// <summary>Gets the translation key of the label.</summary>
    public string? LabelKey { get; private set; }

    /// <summary>Gets a value indicating whether the parameter overrides the statutory default for a tenant.</summary>
    public bool IsOverride => TenantId is not null;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Sets the value and the structured value.</summary>
    /// <param name="value">The numeric value.</param>
    /// <param name="payload">The structured value.</param>
    public void SetValues(decimal? value, JsonElement? payload)
    {
        Value = value;
        Payload = payload;
    }

    /// <summary>Sets the translation key of the label.</summary>
    /// <param name="labelKey">The key.</param>
    public void SetLabelKey(string? labelKey) => LabelKey = labelKey;
}
