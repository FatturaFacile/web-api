// <copyright file="LedgerAccountMappingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="LedgerAccountMapping"/> to "gl_account_mappings".
/// </summary>
public sealed class LedgerAccountMappingConfiguration : IEntityTypeConfiguration<LedgerAccountMapping>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<LedgerAccountMapping> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("gl_account_mappings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(m => m.TenantId);
        _ = builder.Property(m => m.CompanyId);
        _ = builder.Property(m => m.SourceAccountId).IsRequired();
        _ = builder.Property(m => m.TargetAccountId);
        _ = builder.Property(m => m.SourceStandard).HasMaxLength(LedgerAccountMapping.CodeMaxLength).IsRequired();
        _ = builder.Property(m => m.TargetStandard).HasMaxLength(LedgerAccountMapping.CodeMaxLength).IsRequired();
        _ = builder.Property(m => m.TargetAccountCode).HasMaxLength(LedgerAccountMapping.CodeMaxLength).IsRequired();
        _ = builder.Property(m => m.TargetAccountName).HasMaxLength(LedgerAccountMapping.NameMaxLength).IsRequired();
        _ = builder.Property(m => m.MappingType).HasMaxLength(LedgerAccountMapping.CodeMaxLength).IsRequired();
        _ = builder.Property(m => m.IsBidirectional);
        _ = builder.Property(m => m.AllocationPercentage).HasPrecision(18, 4);
        _ = builder.Property(m => m.Notes).HasMaxLength(LedgerAccountMapping.NotesMaxLength);
        _ = builder.Property(m => m.IsActive);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(m => m.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<LedgerAccount>().WithMany().HasForeignKey(m => m.SourceAccountId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<LedgerAccount>().WithMany().HasForeignKey(m => m.TargetAccountId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(m => m.CompanyId);
        _ = builder.HasIndex(m => new { m.TenantId, m.SourceAccountId, m.TargetStandard, m.TargetAccountCode });
    }
}
