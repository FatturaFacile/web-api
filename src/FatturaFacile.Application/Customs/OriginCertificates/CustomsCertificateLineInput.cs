// <copyright file="CustomsCertificateLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Customs.OriginCertificates;

/// <summary>What the caller states about one invoice line.</summary>
/// <param name="InvoiceItemId">The invoice line.</param>
/// <param name="HsCode">The tariff code.</param>
/// <param name="OriginCriterion">The origin criterion.</param>
/// <param name="OriginCriterionDetail">The detail of the criterion.</param>
/// <param name="GrossWeightKg">The gross mass.</param>
public sealed record CustomsCertificateLineInput(Guid? InvoiceItemId, string? HsCode, string? OriginCriterion, string? OriginCriterionDetail, decimal? GrossWeightKg);
