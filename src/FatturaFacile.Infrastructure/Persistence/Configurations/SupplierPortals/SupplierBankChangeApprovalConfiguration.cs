// <copyright file="SupplierBankChangeApprovalConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SupplierPortals;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.SupplierPortals;

/// <summary>Maps <see cref="SupplierBankChangeApproval"/> to "sp_bank_change_approvals".</summary>
public sealed class SupplierBankChangeApprovalConfiguration : IEntityTypeConfiguration<SupplierBankChangeApproval>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SupplierBankChangeApproval> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sp_bank_change_approvals");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.RequestId);
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.Decision).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.Comment).HasMaxLength(2000);
        _ = builder.Property(e => e.DecidedAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.RequestId, e.UserId }).IsUnique();
        _ = builder.HasOne<SupplierBankChange>().WithMany().HasForeignKey(e => e.RequestId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
