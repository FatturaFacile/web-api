// <copyright file="ContractIndexationClauseConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.RecurringContracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ContractIndexationClause"/> to the Laravel table "contract_indexation_clauses".
/// </summary>
public sealed class ContractIndexationClauseConfiguration : IEntityTypeConfiguration<ContractIndexationClause>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ContractIndexationClause> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("contract_indexation_clauses");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(c => c.TenantId);
        _ = builder.Property(c => c.RecurringContractId).IsRequired();
        _ = builder.Property(c => c.IndexType).HasMaxLength(32).IsRequired();
        _ = builder.Property(c => c.BaseIndexValue).HasPrecision(10, 4);
        _ = builder.Property(c => c.BaseIndexPeriod).HasMaxLength(7).IsRequired();
        _ = builder.Property(c => c.AdjustmentFrequencyMonths);
        _ = builder.Property(c => c.PassThroughPercent).HasPrecision(5, 2);
        _ = builder.Property(c => c.FloorPercent).HasPrecision(5, 2);
        _ = builder.Property(c => c.CapPercent).HasPrecision(5, 2);
        _ = builder.Property(c => c.NextAdjustmentDate);
        _ = builder.Property(c => c.LastAdjustedAt);
        _ = builder.Property(c => c.IsActive);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(c => c.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<RecurringContract>().WithMany().HasForeignKey(c => c.RecurringContractId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(c => new { c.TenantId, c.RecurringContractId });
        _ = builder.HasIndex(c => new { c.TenantId, c.NextAdjustmentDate });
    }
}
