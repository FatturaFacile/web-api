// <copyright file="SupplierProfileChangeConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SupplierPortals;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.SupplierPortals;

/// <summary>Maps <see cref="SupplierProfileChange"/> to "sp_profile_changes".</summary>
public sealed class SupplierProfileChangeConfiguration : IEntityTypeConfiguration<SupplierProfileChange>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SupplierProfileChange> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sp_profile_changes");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.SupplierId);
        _ = builder.Property(e => e.RequestedByUserId);
        _ = builder.Property(e => e.CompanyName).HasMaxLength(190);
        _ = builder.Property(e => e.Email).HasMaxLength(190);
        _ = builder.Property(e => e.Phone).HasMaxLength(40);
        _ = builder.Property(e => e.Pec).HasMaxLength(190);
        _ = builder.Property(e => e.SdiCode).HasMaxLength(7);
        _ = builder.Property(e => e.PreviousCompanyName).HasMaxLength(190);
        _ = builder.Property(e => e.PreviousEmail).HasMaxLength(190);
        _ = builder.Property(e => e.PreviousPhone).HasMaxLength(40);
        _ = builder.Property(e => e.PreviousPec).HasMaxLength(190);
        _ = builder.Property(e => e.PreviousSdiCode).HasMaxLength(7);
        _ = builder.Property(e => e.Reason).HasMaxLength(2000);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.DecidedAt);
        _ = builder.Property(e => e.DecidedBy);
        _ = builder.Property(e => e.RejectionReason).HasMaxLength(2000);
        _ = builder.HasIndex(e => new { e.TenantId, e.SupplierId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
