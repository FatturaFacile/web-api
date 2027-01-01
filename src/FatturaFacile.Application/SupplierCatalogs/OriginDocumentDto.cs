// <copyright file="OriginDocumentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>A proof of origin.</summary>
/// <param name="Id">The id.</param>
/// <param name="SupplierId">The supplier id.</param>
/// <param name="DocumentType">The document type.</param>
/// <param name="Number">The number.</param>
/// <param name="IssueDate">The issue date.</param>
/// <param name="ValidUntil">The valid until.</param>
/// <param name="IssuingAuthority">The issuing authority.</param>
/// <param name="AgreementCode">The agreement code.</param>
/// <param name="Status">The status.</param>
/// <param name="Validity">The validity.</param>
/// <param name="DaysLeft">The days left.</param>
/// <param name="HasFile">The has file.</param>
/// <param name="FileName">The file name.</param>
/// <param name="Notes">The notes.</param>
/// <param name="ItemIds">The item ids.</param>
/// <param name="CreatedAt">The created at.</param>
public sealed record OriginDocumentDto(
    Guid Id,
    Guid SupplierId,
    string DocumentType,
    string Number,
    DateOnly IssueDate,
    DateOnly? ValidUntil,
    string? IssuingAuthority,
    string? AgreementCode,
    string Status,
    string Validity,
    int? DaysLeft,
    bool HasFile,
    string? FileName,
    string? Notes,
    IReadOnlyList<Guid> ItemIds,
    DateTime? CreatedAt);
