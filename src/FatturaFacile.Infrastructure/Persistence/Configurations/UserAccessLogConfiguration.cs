// <copyright file="UserAccessLogConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Siem;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="UserAccessLog"/> to "user_access_logs": append only, one hash chain per tenant.</summary>
public sealed class UserAccessLogConfiguration : IEntityTypeConfiguration<UserAccessLog>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<UserAccessLog> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("user_access_logs");
        _ = builder.HasKey(e => e.Id);
        _ = builder.Property(e => e.Id).ValueGeneratedNever();
        _ = builder.Property(e => e.ChainKey).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.PreviousHash).HasMaxLength(ChainedRecord.HashLength).IsRequired();
        _ = builder.Property(e => e.ImmutableHash).HasMaxLength(ChainedRecord.HashLength).IsRequired();
        _ = builder.Property(e => e.EventType).HasMaxLength(AccessEventTypes.MaxLength).IsRequired();
        _ = builder.Property(e => e.Anomaly).HasMaxLength(AccessAnomalies.MaxLength);
        _ = builder.Property(e => e.EmailAttempted).HasMaxLength(130);
        _ = builder.Property(e => e.IpAddress).HasMaxLength(64);
        _ = builder.Property(e => e.GeoCountryCode).HasMaxLength(2);
        _ = builder.Property(e => e.GeoCity).HasMaxLength(120);
        _ = builder.Property(e => e.UserAgent).HasMaxLength(512);
        _ = builder.Property(e => e.ClientPlatform).HasMaxLength(ClientPlatforms.MaxLength).IsRequired();
        _ = builder.Property(e => e.DeviceFingerprint).HasMaxLength(64);
        _ = builder.Property(e => e.MetadataJson).IsRequired();
        _ = builder.HasIndex(e => new { e.ChainKey, e.ChainSequence }).IsUnique().HasDatabaseName("ual_chain_unique");
        _ = builder.HasIndex(e => new { e.TenantId, e.OccurredAt }).HasDatabaseName("ual_occurred_index");
        _ = builder.HasIndex(e => new { e.IpAddress, e.OccurredAt }).HasDatabaseName("ual_ip_index");
        _ = builder.HasIndex(e => new { e.UserId, e.OccurredAt }).HasDatabaseName("ual_user_index");
    }
}
