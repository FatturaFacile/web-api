// <copyright file="JournalNumberSequence.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The counter of the progressive libro giornale numbers of a fiscal year (Laravel table "gl_journal_number_sequences").
/// </summary>
/// <param name="fiscalYearId">The fiscal year.</param>
public sealed class JournalNumberSequence(Guid fiscalYearId) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// Gets the tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the fiscal year of the sequence.
    /// </summary>
    public Guid FiscalYearId { get; } = fiscalYearId;

    /// <summary>
    /// Gets the last number given.
    /// </summary>
    public int LastNumber { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Takes the next number of the sequence.
    /// </summary>
    /// <returns>The number, starting from 1.</returns>
    public int Next()
    {
        LastNumber++;
        return LastNumber;
    }
}
