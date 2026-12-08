// <copyright file="ItalianVatVentilation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ItalianVat;

/// <summary>
/// The ventilation of the daily takings of a retailer that cannot split them by rate (art. 24 DPR 633/1972; Laravel
/// "VatVentilation", table "it_vat_ventilations").
/// </summary>
public sealed class ItalianVatVentilation : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ItalianVatVentilation"/> class.
    /// </summary>
    /// <param name="entryDate">The day of the takings.</param>
    /// <param name="content">The figures.</param>
    /// <param name="registeredAt">The registration time.</param>
    /// <exception cref="ArgumentOutOfRangeException">The takings are negative.</exception>
    public ItalianVatVentilation(DateOnly entryDate, ItalianVatVentilationContent content, DateTime registeredAt)
    {
        ArgumentNullException.ThrowIfNull(content);
        if (content.GrossTakings < 0m)
        {
            throw new ArgumentOutOfRangeException(nameof(content), content.GrossTakings, "The takings cannot be negative.");
        }

        EntryDate = entryDate;
        GrossTakings = content.GrossTakings;
        PurchaseBasisJson = string.IsNullOrWhiteSpace(content.PurchaseBasisJson)
            ? throw new ArgumentException("The purchase basis is required.", nameof(content))
            : content.PurchaseBasisJson;
        BreakdownJson = string.IsNullOrWhiteSpace(content.BreakdownJson)
            ? throw new ArgumentException("The breakdown is required.", nameof(content))
            : content.BreakdownJson;
        TotalTaxable = content.TotalTaxable;
        TotalVat = content.TotalVat;
        RegisteredAt = registeredAt;
    }

    private ItalianVatVentilation()
    {
        PurchaseBasisJson = string.Empty;
        BreakdownJson = string.Empty;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the day of the takings.</summary>
    public DateOnly EntryDate { get; }

    /// <summary>Gets the takings, VAT included.</summary>
    public decimal GrossTakings { get; }

    /// <summary>Gets the purchases by rate used as the split key, as JSON.</summary>
    public string PurchaseBasisJson { get; }

    /// <summary>Gets the split by rate, as JSON.</summary>
    public string BreakdownJson { get; }

    /// <summary>Gets the total taxable amount.</summary>
    public decimal TotalTaxable { get; }

    /// <summary>Gets the total VAT.</summary>
    public decimal TotalVat { get; }

    /// <summary>Gets the registration time.</summary>
    public DateTime? RegisteredAt { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
