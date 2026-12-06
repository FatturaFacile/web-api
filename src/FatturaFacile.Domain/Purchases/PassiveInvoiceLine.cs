// <copyright file="PassiveInvoiceLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Purchases;

/// <summary>
/// A line of a <see cref="PassiveInvoice"/> read from the FatturaPA file (table "passive_invoice_lines"), with its cost
/// account and economic competence period.
/// </summary>
/// <param name="passiveInvoiceId">The owning document.</param>
/// <param name="lineNumber">The line number inside the document.</param>
/// <param name="description">The description.</param>
/// <param name="unitPrice">The unit price.</param>
/// <param name="lineTotal">The taxable total of the line.</param>
/// <param name="taxRate">The VAT rate percentage.</param>
public sealed class PassiveInvoiceLine(Guid passiveInvoiceId, int lineNumber, string description, decimal unitPrice, decimal lineTotal, decimal taxRate) : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the owning document.
    /// </summary>
    public Guid PassiveInvoiceId { get; } = passiveInvoiceId;

    /// <summary>
    /// Gets the line number inside the document.
    /// </summary>
    public int LineNumber { get; } = lineNumber;

    /// <summary>
    /// Gets the description.
    /// </summary>
    public string Description { get; } = description ?? string.Empty;

    /// <summary>
    /// Gets the quantity, when stated.
    /// </summary>
    public decimal? Quantity { get; private set; }

    /// <summary>
    /// Gets the unit of measure, when stated.
    /// </summary>
    public string? UnitOfMeasure { get; private set; }

    /// <summary>
    /// Gets the unit price.
    /// </summary>
    public decimal UnitPrice { get; } = unitPrice;

    /// <summary>
    /// Gets the taxable total of the line.
    /// </summary>
    public decimal LineTotal { get; } = lineTotal;

    /// <summary>
    /// Gets the VAT rate percentage.
    /// </summary>
    public decimal TaxRate { get; } = taxRate;

    /// <summary>
    /// Gets the VAT nature code of a line without VAT.
    /// </summary>
    public string? VatNature { get; private set; }

    /// <summary>
    /// Gets the cost account of the line.
    /// </summary>
    public Guid? CostAccountId { get; private set; }

    /// <summary>
    /// Gets where the cost account comes from.
    /// </summary>
    public string? CostAccountSource { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the line is a capital asset (owned by the fixed assets module, not ported yet).
    /// </summary>
    public bool IsCapitalAsset { get; }

    /// <summary>
    /// Gets the asset category of a capital asset (owned by the fixed assets module, not ported yet).
    /// </summary>
    public Guid? AssetCategoryId { get; }

    /// <summary>
    /// Gets the start of the economic competence period.
    /// </summary>
    public DateOnly? CompetenceStartDate { get; private set; }

    /// <summary>
    /// Gets the end of the economic competence period.
    /// </summary>
    public DateOnly? CompetenceEndDate { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the optional details read from the file.
    /// </summary>
    /// <param name="quantity">The quantity, or <see langword="null"/>.</param>
    /// <param name="unitOfMeasure">The unit of measure, or <see langword="null"/>.</param>
    /// <param name="vatNature">The VAT nature code, or <see langword="null"/>.</param>
    public void SetDetails(decimal? quantity, string? unitOfMeasure, string? vatNature)
    {
        Quantity = quantity;
        UnitOfMeasure = CatalogText.Optional(unitOfMeasure, 50, nameof(unitOfMeasure));
        VatNature = CatalogText.Optional(vatNature, 10, nameof(vatNature));
    }

    /// <summary>
    /// Assigns the cost account of the line.
    /// </summary>
    /// <param name="costAccountId">The cost account.</param>
    /// <param name="source">Where the account comes from.</param>
    public void SetCostAccount(Guid costAccountId, string source)
    {
        CostAccountId = costAccountId;
        CostAccountSource = CatalogText.Required(source, 20, nameof(source));
    }

    /// <summary>
    /// Sets or clears the economic competence period.
    /// </summary>
    /// <param name="start">The first day, or <see langword="null"/>.</param>
    /// <param name="end">The last day, or <see langword="null"/>.</param>
    /// <exception cref="ArgumentException">Only one of the dates is given, or the end is before the start.</exception>
    public void SetCompetence(DateOnly? start, DateOnly? end)
    {
        if ((start is null) != (end is null) || (start is { } from && end is { } to && to < from))
        {
            throw new ArgumentException("The competence period needs both dates, the end not before the start.", nameof(end));
        }

        CompetenceStartDate = start;
        CompetenceEndDate = end;
    }
}
