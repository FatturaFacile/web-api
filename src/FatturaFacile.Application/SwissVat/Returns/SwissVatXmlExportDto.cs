// <copyright file="SwissVatXmlExportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Ledger;
using FatturaFacile.Domain.SwissVat;

namespace FatturaFacile.Application.SwissVat.Returns;

/// <summary>
/// An XML export of a Swiss VAT return as the API shows it (Laravel "SwissVatXmlExportResource"): the document itself is only
/// available through the download endpoint.
/// </summary>
/// <param name="Id">The export.</param>
/// <param name="SwissVatReturnId">The exported return.</param>
/// <param name="AccountingMethod">The accounting method of the return.</param>
/// <param name="PeriodLabel">The label of the period.</param>
/// <param name="SchemaVersion">The schema version.</param>
/// <param name="FileName">The file name.</param>
/// <param name="Sha256Checksum">The SHA-256 checksum of the document.</param>
/// <param name="XsdValid">Whether the document is valid against the schema.</param>
/// <param name="QuadraturaPassed">Whether every blocking quadratura check passed.</param>
/// <param name="ValidationErrors">The validation errors.</param>
/// <param name="ExportedAt">The instant of the export (ISO 8601).</param>
public sealed record SwissVatXmlExportDto(
    Guid Id,
    Guid SwissVatReturnId,
    string AccountingMethod,
    string PeriodLabel,
    string SchemaVersion,
    string FileName,
    string Sha256Checksum,
    bool XsdValid,
    bool QuadraturaPassed,
    JsonElement ValidationErrors,
    string ExportedAt)
{
    /// <summary>
    /// Builds the DTO of an export.
    /// </summary>
    /// <param name="export">The export.</param>
    /// <returns>The DTO.</returns>
    public static SwissVatXmlExportDto From(SwissVatXmlExport export)
    {
        ArgumentNullException.ThrowIfNull(export);
        return new SwissVatXmlExportDto(
            export.Id,
            export.SwissVatReturnId,
            export.AccountingMethod,
            export.PeriodLabel,
            export.SchemaVersion,
            export.FileName,
            export.Sha256Checksum,
            export.XsdValid,
            export.QuadraturaPassed,
            SwissVatReturnJson.Document(export.ValidationErrorsJson, "[]"),
            LedgerDateFormat.Instant(export.ExportedAt)!);
    }
}
