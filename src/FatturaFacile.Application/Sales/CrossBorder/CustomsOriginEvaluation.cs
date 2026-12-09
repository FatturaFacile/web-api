// <copyright file="CustomsOriginEvaluation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;

namespace FatturaFacile.Application.Sales.CrossBorder;

/// <summary>
/// The outcome of the preferential origin evaluation of an invoice.
/// </summary>
/// <param name="ExporterCountry">The country of the company.</param>
/// <param name="ImporterCountry">The country of the customer.</param>
/// <param name="Agreement">The agreement that applies.</param>
/// <param name="PreferentialValue">The value of the preferential lines.</param>
/// <param name="Threshold">The value above which an authorization is needed.</param>
/// <param name="ThresholdCurrency">The currency of the threshold.</param>
/// <param name="AboveThreshold">Whether the value exceeds the threshold.</param>
/// <param name="AuthorizationNumber">The exporter authorization.</param>
/// <param name="AuthorizationType">"rex" or "approved_exporter".</param>
/// <param name="DeclarationAllowed">Whether the exporter may write the declaration.</param>
/// <param name="DutyExemptionEligible">Whether the goods qualify for the preferential duty.</param>
public sealed record CustomsOriginEvaluation(
    string ExporterCountry,
    string ImporterCountry,
    FreeTradeAgreement? Agreement,
    decimal PreferentialValue,
    decimal? Threshold,
    string ThresholdCurrency,
    bool AboveThreshold,
    string? AuthorizationNumber,
    string? AuthorizationType,
    bool DeclarationAllowed,
    bool DutyExemptionEligible);
