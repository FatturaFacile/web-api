// <copyright file="SeparateVatActivityArt36Configuration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.MultiBranch;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="SeparateVatActivityArt36"/> to "separate_vat_activities_art36".</summary>
public sealed class SeparateVatActivityArt36Configuration : IEntityTypeConfiguration<SeparateVatActivityArt36>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SeparateVatActivityArt36> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("separate_vat_activities_art36");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(a => a.TenantId);
        _ = builder.Property(a => a.ActivityCode).HasMaxLength(30).IsRequired();
        _ = builder.Property(a => a.AtecoCode).HasMaxLength(10);
        _ = builder.Property(a => a.Description).HasMaxLength(255).IsRequired();
        _ = builder.Property(a => a.RegimeType).HasMaxLength(40).IsRequired();
        _ = builder.Property(a => a.ProRataDeductionPct).HasPrecision(5, 2);
        _ = builder.Property(a => a.IsMainActivity);
        _ = builder.Property(a => a.IsActive);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(a => a.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(a => new { a.TenantId, a.ActivityCode }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
