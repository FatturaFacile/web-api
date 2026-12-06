// <copyright file="PrivacyRetentionPolicyConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Privacy;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PrivacyRetentionPolicy"/> to "privacy_retention_policies".
/// </summary>
public sealed class PrivacyRetentionPolicyConfiguration : IEntityTypeConfiguration<PrivacyRetentionPolicy>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PrivacyRetentionPolicy> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("privacy_retention_policies");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(x => x.TenantId);
        _ = builder.Property(x => x.EntryKey).HasMaxLength(PrivacyRetentionPolicy.EntryKeyMaxLength).IsRequired();
        _ = builder.Property(x => x.RetentionDays);
        _ = builder.Property(x => x.Action).HasMaxLength(20).IsRequired();
        _ = builder.Property(x => x.IsActive);
        _ = builder.Property(x => x.LegalBasisNote);
        _ = builder.Property(x => x.LastRunAt);
        _ = builder.HasIndex(x => new { x.TenantId, x.EntryKey }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
