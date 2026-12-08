// <copyright file="ItalianVatProRataRate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ItalianVat;

/// <summary>
/// The pro-rata of deduction of a year (art. 19 c. 5 and 19-bis DPR 633/1972; Laravel "VatProRataRate", table
/// "it_vat_pro_rata_rates").
/// </summary>
/// <param name="year">The year.</param>
public sealed class ItalianVatProRataRate(int year) : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the year.</summary>
    public int Year { get; } = year;

    /// <summary>Gets the operations that give the right to deduct.</summary>
    public decimal DeductibleOperations { get; private set; }

    /// <summary>Gets all the operations.</summary>
    public decimal TotalOperations { get; private set; }

    /// <summary>Gets the provisional percentage.</summary>
    public int ProvisionalPercentage { get; private set; } = 100;

    /// <summary>Gets the definitive percentage.</summary>
    public int? DefinitivePercentage { get; private set; }

    /// <summary>Gets a value indicating whether the year is closed.</summary>
    public bool IsDefinitive { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Records the operations of the year and the percentage computed from them.
    /// </summary>
    /// <param name="deductibleOperations">The operations that give the right to deduct.</param>
    /// <param name="totalOperations">All the operations.</param>
    /// <param name="percentage">The percentage.</param>
    /// <param name="definitive">Whether the year is closed with this percentage.</param>
    /// <exception cref="InvalidOperationException">The year is already closed.</exception>
    public void Record(decimal deductibleOperations, decimal totalOperations, int percentage, bool definitive)
    {
        if (IsDefinitive)
        {
            throw new InvalidOperationException("The pro-rata of the year is already closed.");
        }

        DeductibleOperations = deductibleOperations;
        TotalOperations = totalOperations;
        if (definitive)
        {
            DefinitivePercentage = percentage;
            IsDefinitive = true;
        }
        else
        {
            ProvisionalPercentage = percentage;
        }
    }
}
