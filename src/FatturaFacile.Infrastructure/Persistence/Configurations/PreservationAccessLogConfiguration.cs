// <copyright file="PreservationAccessLogConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentTrust;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PreservationAccessLog"/> to the preservation_access_logs table.</summary>
public sealed class PreservationAccessLogConfiguration : IEntityTypeConfiguration<PreservationAccessLog>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PreservationAccessLog> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("preservation_access_logs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PackageId);
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.Action).HasMaxLength(30);
        _ = builder.Property(e => e.IpAddress).HasMaxLength(64);
        _ = builder.Property(e => e.DetailsJson);
        _ = builder.HasIndex(e => new { e.TenantId, e.PackageId });
    }
}
