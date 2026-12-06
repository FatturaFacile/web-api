// <copyright file="GrIrAccountMappingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps the GR/IR account mappings to "grir_account_mappings". The tenant is optional (a default row has none), so the
/// entity carries no automatic tenant filter: the resolver filters explicitly.
/// </summary>
public sealed class GrIrAccountMappingConfiguration : IEntityTypeConfiguration<GrIrAccountMapping>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<GrIrAccountMapping> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("grir_account_mappings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(m => m.TenantId);
        _ = builder.Property(m => m.AccountingStandard).HasMaxLength(255).IsRequired();
        _ = builder.Property(m => m.ClearingAccountCode).HasMaxLength(255).IsRequired();
        _ = builder.Property(m => m.ClearingAccountName).HasMaxLength(255).IsRequired();
        _ = builder.Property(m => m.AccruedAccountCode).HasMaxLength(255).IsRequired();
        _ = builder.Property(m => m.AccruedAccountName).HasMaxLength(255).IsRequired();
        _ = builder.Property(m => m.IsActive);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(m => m.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(m => new { m.TenantId, m.AccountingStandard });
    }
}
