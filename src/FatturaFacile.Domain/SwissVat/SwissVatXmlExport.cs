// <copyright file="SwissVatXmlExport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SwissVat;

/// <summary>
/// An eCH-0217 XML export of a Swiss VAT return (Laravel "SwissVatXmlExport", table "swiss_vat_xml_exports"): the file, its
/// checksum and the outcome of its validation, kept so that it can be downloaded again.
/// </summary>
public sealed class SwissVatXmlExport : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The version of the eCH schema the exports follow.
    /// </summary>
    public const string DefaultSchemaVersion = "eCH-0217-v2.0";

    /// <summary>
    /// The maximum length of the file name.
    /// </summary>
    public const int FileNameMaxLength = 190;

    /// <summary>
    /// The length of a SHA-256 checksum in hexadecimal.
    /// </summary>
    public const int ChecksumLength = 64;

    /// <summary>
    /// Initializes a new instance of the <see cref="SwissVatXmlExport"/> class.
    /// </summary>
    /// <param name="returnId">The exported return.</param>
    /// <param name="accountingMethod">The accounting method of the return.</param>
    /// <param name="periodLabel">The period label of the return.</param>
    /// <param name="fileName">The file name.</param>
    /// <param name="xmlPayload">The XML document.</param>
    /// <param name="sha256Checksum">The SHA-256 checksum of the document in hexadecimal.</param>
    /// <param name="exportedAt">The instant of the export.</param>
    /// <exception cref="ArgumentException">A value is not valid.</exception>
    public SwissVatXmlExport(Guid returnId, string accountingMethod, string periodLabel, string fileName, string xmlPayload, string sha256Checksum, DateTime exportedAt)
    {
        if (returnId == Guid.Empty)
        {
            throw new ArgumentException("The return is required.", nameof(returnId));
        }

        SwissVatReturnId = returnId;
        AccountingMethod = CatalogText.Required(accountingMethod, 20, nameof(accountingMethod));
        PeriodLabel = CatalogText.Required(periodLabel, SwissVatReturn.PeriodLabelMaxLength, nameof(periodLabel));
        FileName = CatalogText.Required(fileName, FileNameMaxLength, nameof(fileName));
        XmlPayload = CatalogText.Required(xmlPayload, int.MaxValue, nameof(xmlPayload));
        Sha256Checksum = CatalogText.Required(sha256Checksum, ChecksumLength, nameof(sha256Checksum));
        ExportedAt = exportedAt;
    }

    private SwissVatXmlExport()
    {
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the exported return.
    /// </summary>
    public Guid SwissVatReturnId { get; }

    /// <summary>
    /// Gets the accounting method of the return when it was exported.
    /// </summary>
    public string AccountingMethod { get; } = string.Empty;

    /// <summary>
    /// Gets the period label of the return.
    /// </summary>
    public string PeriodLabel { get; } = string.Empty;

    /// <summary>
    /// Gets the schema version.
    /// </summary>
    public string SchemaVersion { get; } = DefaultSchemaVersion;

    /// <summary>
    /// Gets the file name.
    /// </summary>
    public string FileName { get; } = string.Empty;

    /// <summary>
    /// Gets the SHA-256 checksum of the document in hexadecimal.
    /// </summary>
    public string Sha256Checksum { get; } = string.Empty;

    /// <summary>
    /// Gets a value indicating whether the document is valid against the schema.
    /// </summary>
    public bool XsdValid { get; private set; }

    /// <summary>
    /// Gets a value indicating whether every blocking quadratura check passed when the export was made.
    /// </summary>
    public bool QuadraturaPassed { get; private set; }

    /// <summary>
    /// Gets the JSON array of the validation errors.
    /// </summary>
    public string? ValidationErrorsJson { get; private set; }

    /// <summary>
    /// Gets the XML document.
    /// </summary>
    public string XmlPayload { get; } = string.Empty;

    /// <summary>
    /// Gets the instant of the export.
    /// </summary>
    public DateTime ExportedAt { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Records the outcome of the validation of the document.
    /// </summary>
    /// <param name="xsdValid">Whether the document is valid against the schema.</param>
    /// <param name="quadraturaPassed">Whether every blocking quadratura check passed.</param>
    /// <param name="validationErrorsJson">The JSON array of the validation errors.</param>
    public void RecordValidation(bool xsdValid, bool quadraturaPassed, string? validationErrorsJson)
    {
        XsdValid = xsdValid;
        QuadraturaPassed = quadraturaPassed;
        ValidationErrorsJson = validationErrorsJson;
    }
}
