// <copyright file="FiscalFiguresDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.AgentCommissions.Common;

namespace FatturaFacile.Application.AgentCommissions.Statements;

/// <summary>
/// The fiscal figures of a statement as the client sees them and as they are frozen in the snapshot of the statement: amounts as
/// text with two decimals and rates as text with four, under the keys of the Laravel "FiscalEngine::settle".
/// </summary>
public sealed class FiscalFiguresDto
{
    /// <summary>Gets the Enasarco mandate.</summary>
    [JsonPropertyName("mandate")]
    public required string Mandate { get; init; }

    /// <summary>Gets a value indicating whether Enasarco and FIRR apply to the agent.</summary>
    [JsonPropertyName("applies_enasarco")]
    public required bool AppliesEnasarco { get; init; }

    /// <summary>Gets the commission subject to Enasarco.</summary>
    [JsonPropertyName("enasarco_base")]
    public required string EnasarcoBase { get; init; }

    /// <summary>Gets the Enasarco contribution of the agent.</summary>
    [JsonPropertyName("enasarco_agent")]
    public required string EnasarcoAgent { get; init; }

    /// <summary>Gets the Enasarco contribution of the company.</summary>
    [JsonPropertyName("enasarco_company")]
    public required string EnasarcoCompany { get; init; }

    /// <summary>Gets the FIRR accrued.</summary>
    [JsonPropertyName("firr")]
    public required string Firr { get; init; }

    /// <summary>Gets the base of the withholding tax.</summary>
    [JsonPropertyName("withholding_base")]
    public required string WithholdingBase { get; init; }

    /// <summary>Gets the withholding tax.</summary>
    [JsonPropertyName("withholding")]
    public required string Withholding { get; init; }

    /// <summary>Gets the VAT.</summary>
    [JsonPropertyName("vat")]
    public required string Vat { get; init; }

    /// <summary>Gets the yearly ceiling, or <see langword="null"/>.</summary>
    [JsonPropertyName("massimale")]
    public string? Massimale { get; init; }

    /// <summary>Gets the yearly floor, or <see langword="null"/>.</summary>
    [JsonPropertyName("minimale")]
    public string? Minimale { get; init; }

    /// <summary>Gets a value indicating whether the ceiling was reached.</summary>
    [JsonPropertyName("massimale_reached")]
    public required bool MassimaleReached { get; init; }

    /// <summary>Gets a value indicating whether the floor was reached.</summary>
    [JsonPropertyName("minimale_reached")]
    public required bool MinimaleReached { get; init; }

    /// <summary>Gets what is missing to the floor.</summary>
    [JsonPropertyName("minimale_shortfall")]
    public required string MinimaleShortfall { get; init; }

    /// <summary>Gets the commission of the year after the settlement.</summary>
    [JsonPropertyName("commission_ytd_after")]
    public required string CommissionYtdAfter { get; init; }

    /// <summary>Gets the Enasarco base of the year after the settlement.</summary>
    [JsonPropertyName("enasarco_base_ytd_after")]
    public required string EnasarcoBaseYtdAfter { get; init; }

    /// <summary>Gets the Enasarco contribution of the agent after the settlement.</summary>
    [JsonPropertyName("enasarco_agent_ytd_after")]
    public required string EnasarcoAgentYtdAfter { get; init; }

    /// <summary>Gets the Enasarco contribution of the company after the settlement.</summary>
    [JsonPropertyName("enasarco_company_ytd_after")]
    public required string EnasarcoCompanyYtdAfter { get; init; }

    /// <summary>Gets the FIRR of the year after the settlement.</summary>
    [JsonPropertyName("firr_ytd_after")]
    public required string FirrYtdAfter { get; init; }

    /// <summary>Gets the rate of the Enasarco contribution of the agent; left out outside the Italian regime.</summary>
    [JsonPropertyName("enasarco_agent_rate")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? EnasarcoAgentRate { get; init; }

    /// <summary>Gets the rate of the Enasarco contribution of the company; left out outside the Italian regime.</summary>
    [JsonPropertyName("enasarco_company_rate")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? EnasarcoCompanyRate { get; init; }

    /// <summary>Gets the rate of the withholding tax; left out outside the Italian regime.</summary>
    [JsonPropertyName("withholding_rate")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? WithholdingRate { get; init; }

    /// <summary>Gets the VAT rate; left out when no VAT is charged.</summary>
    [JsonPropertyName("vat_rate")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? VatRate { get; init; }

    /// <summary>Builds the figures as the client sees them.</summary>
    /// <param name="figures">The figures.</param>
    /// <returns>The answer.</returns>
    public static FiscalFiguresDto From(FiscalFigures figures)
    {
        ArgumentNullException.ThrowIfNull(figures);
        return new FiscalFiguresDto
        {
            Mandate = figures.Mandate,
            AppliesEnasarco = figures.AppliesEnasarco,
            EnasarcoBase = Money(figures.EnasarcoBase),
            EnasarcoAgent = Money(figures.EnasarcoAgent),
            EnasarcoCompany = Money(figures.EnasarcoCompany),
            Firr = Money(figures.Firr),
            WithholdingBase = Money(figures.WithholdingBase),
            Withholding = Money(figures.Withholding),
            Vat = Money(figures.Vat),
            Massimale = MoneyOrNull(figures.Massimale),
            Minimale = MoneyOrNull(figures.Minimale),
            MassimaleReached = figures.MassimaleReached,
            MinimaleReached = figures.MinimaleReached,
            MinimaleShortfall = Money(figures.MinimaleShortfall),
            CommissionYtdAfter = Money(figures.CommissionYtdAfter),
            EnasarcoBaseYtdAfter = Money(figures.EnasarcoBaseYtdAfter),
            EnasarcoAgentYtdAfter = Money(figures.EnasarcoAgentYtdAfter),
            EnasarcoCompanyYtdAfter = Money(figures.EnasarcoCompanyYtdAfter),
            FirrYtdAfter = Money(figures.FirrYtdAfter),
            EnasarcoAgentRate = Rate(figures.EnasarcoAgentRate),
            EnasarcoCompanyRate = Rate(figures.EnasarcoCompanyRate),
            WithholdingRate = Rate(figures.WithholdingRate),
            VatRate = Rate(figures.VatRate),
        };
    }

    private static string Money(decimal value) => DecimalText.Format(value, DecimalText.AmountScale);

    private static string? MoneyOrNull(decimal? value) => DecimalText.FormatOrNull(value, DecimalText.AmountScale);

    private static string? Rate(decimal? value) => DecimalText.FormatOrNull(value, DecimalText.RateScale);
}
