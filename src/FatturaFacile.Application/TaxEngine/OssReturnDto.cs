// <copyright file="OssReturnDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxEngine;

/// <summary>A quarterly OSS / IOSS return.</summary>
public sealed class OssReturnDto
{
    /// <summary>Gets or sets the return.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the scheme.</summary>
    public string RegimeType { get; set; } = string.Empty;

    /// <summary>Gets or sets the quarter.</summary>
    public string QuarterPeriod { get; set; } = string.Empty;

    /// <summary>Gets or sets the first day.</summary>
    public DateOnly PeriodStartDate { get; set; }

    /// <summary>Gets or sets the last day.</summary>
    public DateOnly PeriodEndDate { get; set; }

    /// <summary>Gets or sets the Member State.</summary>
    public string MemberStateOfIdentification { get; set; } = string.Empty;

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>Gets or sets the base.</summary>
    public decimal TotalTaxableBaseEur { get; set; }

    /// <summary>Gets or sets the VAT due.</summary>
    public decimal TotalOssVatPayableEur { get; set; }

    /// <summary>Gets or sets the ledger lines.</summary>
    public int TransactionCount { get; set; }

    /// <summary>Gets or sets the XML file.</summary>
    public Guid? ExportedXmlFileId { get; set; }

    /// <summary>Gets or sets a value indicating whether the return is left out of the Italian periodic VAT settlement.</summary>
    public bool LipeExcluded { get; set; } = true;

    /// <summary>Gets or sets the lines.</summary>
    public IReadOnlyList<OssReturnLineDto> Lines { get; set; } = [];

    /// <summary>Gets or sets the creation time.</summary>
    public DateTime? CreatedAt { get; set; }
}
