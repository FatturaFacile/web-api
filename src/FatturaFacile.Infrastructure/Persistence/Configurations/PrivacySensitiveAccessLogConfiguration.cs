// <copyright file="PrivacySensitiveAccessLogConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Privacy;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PrivacySensitiveAccessLog"/> to "privacy_sensitive_access_logs".
/// </summary>
public sealed class PrivacySensitiveAccessLogConfiguration : IEntityTypeConfiguration<PrivacySensitiveAccessLog>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PrivacySensitiveAccessLog> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("privacy_sensitive_access_logs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(x => x.TenantId);
        _ = builder.Property(x => x.UserId);
        _ = builder.Property(x => x.SubjectType).HasMaxLength(30).IsRequired();
        _ = builder.Property(x => x.SubjectId).HasMaxLength(PrivacySensitiveAccessLog.SubjectIdMaxLength).IsRequired();
        _ = builder.Property(x => x.DataCategory).HasMaxLength(60).IsRequired();
        _ = builder.Property(x => x.Action).HasMaxLength(60).IsRequired();
        _ = builder.Property(x => x.IpAddress).HasMaxLength(64);
        _ = builder.Property(x => x.OccurredAt);
        _ = builder.HasIndex(x => new { x.TenantId, x.OccurredAt });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
