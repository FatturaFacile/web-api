// <copyright file="DossierDefense.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TransferPricing;

/// <summary>The arm's length defense of an agreement.</summary>
/// <param name="AgreementId">The agreement.</param>
/// <param name="ContractCode">The contract code.</param>
/// <param name="Indicator">The indicator.</param>
/// <param name="Value">The value.</param>
/// <param name="Q1">The first quartile.</param>
/// <param name="Median">The median.</param>
/// <param name="Q3">The third quartile.</param>
/// <param name="Status">The position.</param>
/// <param name="MarkupPercentage">The contractual mark-up.</param>
public sealed record DossierDefense(
    Guid AgreementId,
    string ContractCode,
    string Indicator,
    decimal? Value,
    decimal? Q1,
    decimal? Median,
    decimal? Q3,
    string Status,
    string MarkupPercentage);
