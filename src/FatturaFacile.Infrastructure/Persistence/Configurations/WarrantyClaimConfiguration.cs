// <copyright file="WarrantyClaimConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Returns;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="WarrantyClaim"/> to the table "returns_warranty_claims".
/// </summary>
public sealed class WarrantyClaimConfiguration : IEntityTypeConfiguration<WarrantyClaim>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<WarrantyClaim> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("returns_warranty_claims");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(c => c.TenantId);
        _ = builder.Property(c => c.ClaimNumber).HasMaxLength(WarrantyClaim.NumberMaxLength).IsRequired();
        _ = builder.Property(c => c.WarrantyId);
        _ = builder.Property(c => c.RmaId);
        _ = builder.Property(c => c.ClaimDate);
        _ = builder.Property(c => c.Description).HasMaxLength(WarrantyClaim.DescriptionMaxLength).IsRequired();
        _ = builder.Property(c => c.Status).HasMaxLength(16).IsRequired();
        _ = builder.Property(c => c.IsValid);
        _ = builder.Property(c => c.ValidityNote).HasMaxLength(WarrantyClaim.ValidityNoteMaxLength);
        _ = builder.Property(c => c.DecisionNotes).HasMaxLength(WarrantyClaim.NotesMaxLength);
        _ = builder.Property(c => c.DecidedAt);
        _ = builder.Property(c => c.ResolvedAt);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(c => c.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(c => new { c.TenantId, c.ClaimNumber }).IsUnique();
        _ = builder.HasIndex(c => new { c.TenantId, c.Status });
        _ = builder.HasIndex(c => new { c.TenantId, c.WarrantyId });
        _ = builder.HasIndex(c => new { c.TenantId, c.RmaId });
    }
}
