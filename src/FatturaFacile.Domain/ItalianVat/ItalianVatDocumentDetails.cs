// <copyright file="ItalianVatDocumentDetails.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ItalianVat;

/// <summary>
/// The document behind a VAT register line.
/// </summary>
/// <param name="DocumentKind">The kind of the document.</param>
/// <param name="DocumentDate">The date of the document.</param>
/// <param name="DocumentNumber">The number of the document.</param>
/// <param name="DocumentTypeCode">The FatturaPA document type (TD01 and so on).</param>
/// <param name="ContactId">The customer or supplier.</param>
/// <param name="CounterpartyName">The name of the counterparty.</param>
/// <param name="CounterpartyVat">The VAT number of the counterparty.</param>
/// <param name="SourceType">The type of the record the line comes from.</param>
/// <param name="SourceId">The record the line comes from.</param>
/// <param name="BranchId">The branch (Mod 185).</param>
/// <param name="SeparateVatActivityArt36Id">The separate VAT activity of art. 36 DPR 633/72 (Mod 185).</param>
/// <param name="Notes">The notes.</param>
public sealed record ItalianVatDocumentDetails(
    string DocumentKind,
    DateOnly? DocumentDate = null,
    string? DocumentNumber = null,
    string? DocumentTypeCode = null,
    Guid? ContactId = null,
    string? CounterpartyName = null,
    string? CounterpartyVat = null,
    string? SourceType = null,
    Guid? SourceId = null,
    Guid? BranchId = null,
    Guid? SeparateVatActivityArt36Id = null,
    string? Notes = null);
