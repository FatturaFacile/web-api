// <copyright file="FxCashPoolParticipantConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FxHedging;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="FxCashPoolParticipant"/> to the Laravel table "fxh_cash_pool_participants".</summary>
public sealed class FxCashPoolParticipantConfiguration : IEntityTypeConfiguration<FxCashPoolParticipant>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<FxCashPoolParticipant> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("fxh_cash_pool_participants");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PoolId);
        _ = builder.Property(e => e.SubsidiaryCompanyId);
        _ = builder.Property(e => e.SubsidiaryBankAccountId);
        _ = builder.Property(e => e.IntercompanyCurrentAccountId);
        _ = builder.Property(e => e.Jurisdiction).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.TargetFloor).HasPrecision(18, 2);
        _ = builder.Property(e => e.TargetCeiling).HasPrecision(18, 2);
        _ = builder.Property(e => e.IsActive);
        _ = builder.HasOne<FxCashPool>().WithMany().HasForeignKey(e => e.PoolId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.PoolId, e.SubsidiaryBankAccountId }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.PoolId });
    }
}
