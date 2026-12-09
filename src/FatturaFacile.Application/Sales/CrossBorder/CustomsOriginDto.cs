// <copyright file="CustomsOriginDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.CrossBorder;

/// <summary>
/// The preferential origin of an invoice and its declaration.
/// </summary>
/// <param name="ExporterCountry">The country of the company.</param>
/// <param name="ImporterCountry">The country of the customer.</param>
/// <param name="FreeTradeAgreementId">The agreement that applies.</param>
/// <param name="FreeTradeAgreementCode">Its code.</param>
/// <param name="PreferentialValue">The value of the preferential lines.</param>
/// <param name="Threshold">The value above which an authorization is needed.</param>
/// <param name="ThresholdCurrency">The currency of the threshold.</param>
/// <param name="AboveThreshold">Whether the value exceeds the threshold.</param>
/// <param name="AuthorizationNumber">The exporter authorization.</param>
/// <param name="AuthorizationType">"rex" or "approved_exporter".</param>
/// <param name="DeclarationAllowed">Whether the exporter may write the declaration.</param>
/// <param name="DutyExemptionEligible">Whether the goods qualify for the preferential duty.</param>
/// <param name="Locale">The language of the declaration.</param>
/// <param name="DeclarationText">The declaration.</param>
/// <param name="Applied">Whether the outcome was stored on the invoice.</param>
public sealed record CustomsOriginDto(
    string ExporterCountry,
    string ImporterCountry,
    Guid? FreeTradeAgreementId,
    string? FreeTradeAgreementCode,
    decimal PreferentialValue,
    decimal? Threshold,
    string ThresholdCurrency,
    bool AboveThreshold,
    string? AuthorizationNumber,
    string? AuthorizationType,
    bool DeclarationAllowed,
    bool DutyExemptionEligible,
    string Locale,
    string? DeclarationText,
    bool Applied);
