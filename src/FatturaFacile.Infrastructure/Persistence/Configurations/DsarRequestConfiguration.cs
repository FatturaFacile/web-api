// <copyright file="DsarRequestConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Privacy;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="DsarRequest"/> to "privacy_dsar_requests".
/// </summary>
public sealed class DsarRequestConfiguration : IEntityTypeConfiguration<DsarRequest>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DsarRequest> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("privacy_dsar_requests");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.RequestNumber).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.SubjectType).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.SubjectEntityId).HasMaxLength(64);
        _ = builder.Property(e => e.SubjectEmail).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.SubjectFullName).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.RequestType).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.ReceivedAt).IsRequired();
        _ = builder.Property(e => e.StatutoryDeadlineAt).IsRequired();
        _ = builder.Property(e => e.DeadlineExtended);
        _ = builder.Property(e => e.ExtensionJustification);
        _ = builder.Property(e => e.Status).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.IdentityVerifiedAt);
        _ = builder.Property(e => e.IdentityVerificationMethod).HasMaxLength(80);
        _ = builder.Property(e => e.CompletedAt);
        _ = builder.Property(e => e.RefusalLegalJustification);
        _ = builder.Property(e => e.ExportArtifactPath).HasMaxLength(500);
        _ = builder.Property(e => e.PackageStatus).HasMaxLength(40);
        _ = builder.Property(e => e.AuditNotes);
        _ = builder.Ignore(e => e.IsClosed);

        _ = builder.HasIndex(e => new { e.TenantId, e.RequestNumber }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
