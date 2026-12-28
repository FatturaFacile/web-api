// <copyright file="ApiaryConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Beekeeping;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Beekeeping;

/// <summary>Maps <see cref="Apiary"/> to the bee_apiaries table.</summary>
public sealed class ApiaryConfiguration : IEntityTypeConfiguration<Apiary>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<Apiary> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("bee_apiaries");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Code).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(200).IsRequired();
        _ = builder.Property(e => e.Country).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.Municipality).HasMaxLength(120);
        _ = builder.Property(e => e.ProvinceCanton).HasMaxLength(4);
        _ = builder.Property(e => e.RegistryCode).HasMaxLength(60);
        _ = builder.Property(e => e.ApiaryType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Latitude).HasPrecision(10, 7);
        _ = builder.Property(e => e.Longitude).HasPrecision(10, 7);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code });
    }
}
