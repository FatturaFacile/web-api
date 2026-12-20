// <copyright file="PreservationVerificationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentTrust;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PreservationVerification"/> to the preservation_verifications table.</summary>
public sealed class PreservationVerificationConfiguration : IEntityTypeConfiguration<PreservationVerification>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PreservationVerification> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("preservation_verifications");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PackageId);
        _ = builder.Property(e => e.Result).HasMaxLength(20);
        _ = builder.Property(e => e.Trigger).HasMaxLength(20);
        _ = builder.Property(e => e.ManifestOk);
        _ = builder.Property(e => e.CheckedItems);
        _ = builder.Property(e => e.FailedItems);
        _ = builder.Property(e => e.FailuresJson);
        _ = builder.Property(e => e.VerifiedAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.PackageId });
    }
}
