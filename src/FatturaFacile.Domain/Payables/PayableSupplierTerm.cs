// <copyright file="PayableSupplierTerm.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Payables;

/// <summary>
/// A cash-discount agreement with a supplier (table "ap_supplier_terms"): the percentage off when the document is paid within
/// the discount days of its date.
/// </summary>
/// <param name="supplierId">The supplier.</param>
/// <param name="skontoPercentage">The discount percentage.</param>
/// <param name="skontoDays">The days within which the discount applies.</param>
public sealed class PayableSupplierTerm(Guid supplierId, decimal skontoPercentage, int skontoDays) : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the supplier.
    /// </summary>
    public Guid SupplierId { get; } = supplierId;

    /// <summary>
    /// Gets the days of the net payment term.
    /// </summary>
    public int? NetDays { get; private set; }

    /// <summary>
    /// Gets the discount percentage.
    /// </summary>
    public decimal SkontoPercentage { get; private set; } = skontoPercentage;

    /// <summary>
    /// Gets the days within which the discount applies.
    /// </summary>
    public int SkontoDays { get; private set; } = skontoDays;

    /// <summary>
    /// Gets the payment clause the agreement was read from.
    /// </summary>
    public string? Clause { get; private set; }

    /// <summary>
    /// Gets the reference (a contract number).
    /// </summary>
    public string? Reference { get; private set; }

    /// <summary>
    /// Gets the first day the agreement applies.
    /// </summary>
    public DateOnly? ValidFrom { get; private set; }

    /// <summary>
    /// Gets the last day the agreement applies.
    /// </summary>
    public DateOnly? ValidTo { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the agreement is active.
    /// </summary>
    public bool IsActive { get; private set; } = true;

    /// <summary>
    /// Gets the notes.
    /// </summary>
    public string? Notes { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the discount of the agreement.
    /// </summary>
    /// <param name="percentage">The discount percentage.</param>
    /// <param name="days">The days within which the discount applies.</param>
    public void SetSkonto(decimal percentage, int days)
    {
        SkontoPercentage = percentage;
        SkontoDays = days;
    }

    /// <summary>
    /// Describes the agreement.
    /// </summary>
    /// <param name="netDays">The net payment days, or <see langword="null"/>.</param>
    /// <param name="clause">The clause, or <see langword="null"/>.</param>
    /// <param name="reference">The reference, or <see langword="null"/>.</param>
    /// <param name="validFrom">The first day, or <see langword="null"/>.</param>
    /// <param name="validTo">The last day, or <see langword="null"/>.</param>
    /// <param name="isActive">Whether the agreement is active.</param>
    /// <param name="notes">The notes, or <see langword="null"/>.</param>
    public void Describe(int? netDays, string? clause, string? reference, DateOnly? validFrom, DateOnly? validTo, bool isActive, string? notes)
    {
        NetDays = netDays;
        Clause = clause;
        Reference = reference;
        ValidFrom = validFrom;
        ValidTo = validTo;
        IsActive = isActive;
        Notes = notes;
    }

    /// <summary>
    /// Determines whether the agreement applies to a document date.
    /// </summary>
    /// <param name="date">The document date.</param>
    /// <returns><see langword="true"/> when the agreement is active and the date is inside its validity.</returns>
    public bool AppliesOn(DateOnly date)
    {
        var started = ValidFrom is null || ValidFrom.Value <= date;
        var notEnded = ValidTo is null || ValidTo.Value >= date;
        return IsActive && started && notEnded;
    }
}
