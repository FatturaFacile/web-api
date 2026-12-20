// <copyright file="ArubaMulticedenteConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ArubaMulticedente"/> to the aruba_multicedenti table.</summary>
public sealed class ArubaMulticedenteConfiguration : IEntityTypeConfiguration<ArubaMulticedente>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ArubaMulticedente> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("aruba_multicedenti");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ArubaId).HasMaxLength(190);
        _ = builder.Property(e => e.CountryCode).HasMaxLength(2);
        _ = builder.Property(e => e.VatCode).HasMaxLength(30);
        _ = builder.Property(e => e.Description).HasMaxLength(255);
        _ = builder.Property(e => e.Status).HasMaxLength(30);
        _ = builder.Property(e => e.UsedSpaceKb);
        _ = builder.Property(e => e.ArubaCreatedAt);
        _ = builder.Property(e => e.Report).HasConversion(ArubaJsonConversions.StringMapConverter, ArubaJsonConversions.StringMapComparer);
        _ = builder.Property(e => e.SyncedAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.ArubaId });
    }
}
