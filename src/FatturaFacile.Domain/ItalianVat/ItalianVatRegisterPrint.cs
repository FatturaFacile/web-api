// <copyright file="ItalianVatRegisterPrint.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ItalianVat;

/// <summary>
/// The definitive print (stampa definitiva) of a register range with its virtual numbering stamp (Laravel "VatRegisterPrint",
/// table "it_vat_register_prints"). The stamp reference, the page range and the content hash are the audit trail that proves
/// the printed lines were not altered. A print is immutable: it exposes no way to change it.
/// </summary>
public sealed class ItalianVatRegisterPrint : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The length of the content hash.</summary>
    public const int HashLength = 64;

    /// <summary>The maximum length of the stamp reference.</summary>
    public const int StampMaxLength = 40;

    /// <summary>
    /// Initializes a new instance of the <see cref="ItalianVatRegisterPrint"/> class.
    /// </summary>
    /// <param name="section">The printed sectional.</param>
    /// <param name="range">The printed range.</param>
    /// <param name="totals">The totals and hash.</param>
    /// <param name="printedAt">The instant of the print (UTC).</param>
    /// <param name="printedBy">The user who printed.</param>
    public ItalianVatRegisterPrint(ItalianVatSection section, ItalianVatPrintRange range, ItalianVatPrintTotals totals, DateTime printedAt, Guid? printedBy)
    {
        ArgumentNullException.ThrowIfNull(section);
        ArgumentNullException.ThrowIfNull(range);
        ArgumentNullException.ThrowIfNull(totals);
        SectionId = section.Id;
        Year = range.Year;
        PeriodFrom = range.PeriodFrom;
        PeriodTo = range.PeriodTo;
        FirstProtocol = range.FirstProtocol;
        LastProtocol = range.LastProtocol;
        EntriesCount = range.EntriesCount;
        PageFrom = range.PageFrom;
        PageTo = range.PageTo;
        TotalTaxable = totals.TotalTaxable;
        TotalVat = totals.TotalVat;
        TotalDeductibleVat = totals.TotalDeductibleVat;
        ContentHash = totals.ContentHash;
        StampReference = string.Create(CultureInfo.InvariantCulture, $"{section.Code}/{range.Year}/{range.PageFrom}-{range.PageTo}");
        PrintedAt = printedAt;
        PrintedBy = printedBy;
    }

    private ItalianVatRegisterPrint()
    {
        ContentHash = string.Empty;
        StampReference = string.Empty;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the sectional.</summary>
    public Guid SectionId { get; }

    /// <summary>Gets the register year.</summary>
    public int Year { get; }

    /// <summary>Gets the date of the first printed line.</summary>
    public DateOnly PeriodFrom { get; }

    /// <summary>Gets the date the print closes.</summary>
    public DateOnly PeriodTo { get; }

    /// <summary>Gets the first printed protocol.</summary>
    public int FirstProtocol { get; }

    /// <summary>Gets the last printed protocol.</summary>
    public int LastProtocol { get; }

    /// <summary>Gets the number of printed lines.</summary>
    public int EntriesCount { get; }

    /// <summary>Gets the first page.</summary>
    public int PageFrom { get; }

    /// <summary>Gets the last page.</summary>
    public int PageTo { get; }

    /// <summary>Gets the taxable total.</summary>
    public decimal TotalTaxable { get; }

    /// <summary>Gets the VAT total.</summary>
    public decimal TotalVat { get; }

    /// <summary>Gets the deductible VAT total.</summary>
    public decimal TotalDeductibleVat { get; }

    /// <summary>Gets the SHA-256 of the printed lines.</summary>
    public string ContentHash { get; }

    /// <summary>Gets the virtual stamp reference.</summary>
    public string StampReference { get; }

    /// <summary>Gets the instant of the print (UTC).</summary>
    public DateTime PrintedAt { get; }

    /// <summary>Gets the user who printed.</summary>
    public Guid? PrintedBy { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
