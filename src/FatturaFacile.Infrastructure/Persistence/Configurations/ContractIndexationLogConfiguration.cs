// <copyright file="ContractIndexationLogConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.RecurringContracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ContractIndexationLog"/> to the Laravel table "contract_indexation_logs".
/// </summary>
public sealed class ContractIndexationLogConfiguration : IEntityTypeConfiguration<ContractIndexationLog>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ContractIndexationLog> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("contract_indexation_logs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(l => l.TenantId);
        _ = builder.Property(l => l.RecurringContractId).IsRequired();
        _ = builder.Property(l => l.ClauseId).IsRequired();
        _ = builder.Property(l => l.PeriodFrom).HasMaxLength(7).IsRequired();
        _ = builder.Property(l => l.PeriodTo).HasMaxLength(7).IsRequired();
        _ = builder.Property(l => l.OldIndexValue).HasPrecision(10, 4);
        _ = builder.Property(l => l.NewIndexValue).HasPrecision(10, 4);
        _ = builder.Property(l => l.RawDeltaPercent).HasPrecision(10, 4);
        _ = builder.Property(l => l.AppliedDeltaPercent).HasPrecision(10, 4);
        _ = builder.Property(l => l.OldRecurringTotal).HasPrecision(15, 4);
        _ = builder.Property(l => l.NewRecurringTotal).HasPrecision(15, 4);
        _ = builder.Property(l => l.AppliedAt);
        _ = builder.Property(l => l.AppliedByUserId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(l => l.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<RecurringContract>().WithMany().HasForeignKey(l => l.RecurringContractId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ContractIndexationClause>().WithMany().HasForeignKey(l => l.ClauseId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(l => new { l.TenantId, l.RecurringContractId });
    }
}
