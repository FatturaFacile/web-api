// <copyright file="OaiFatturaFacts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>The header facts of a FatturaPA document.</summary>
/// <param name="DocumentType">The document type.</param>
/// <param name="DocumentNumber">The number.</param>
/// <param name="IssueDate">The date.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Total">The total.</param>
/// <param name="IssuerVat">The VAT identifier of the issuer, with its country.</param>
/// <param name="IssuerName">The issuer.</param>
/// <param name="RecipientName">The recipient.</param>
/// <param name="RecipientCode">The recipient code.</param>
public sealed record OaiFatturaFacts(
    string? DocumentType,
    string? DocumentNumber,
    string? IssueDate,
    string? Currency,
    decimal? Total,
    string? IssuerVat,
    string? IssuerName,
    string? RecipientName,
    string? RecipientCode);
