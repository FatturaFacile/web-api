// <copyright file="DataRetentionRuleConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Privacy;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="DataRetentionRule"/> to "privacy_retention_rules".
/// </summary>
public sealed class DataRetentionRuleConfiguration : IEntityTypeConfiguration<DataRetentionRule>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DataRetentionRule> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("privacy_retention_rules");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ModuleCode).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.EntityClass).HasMaxLength(120).IsRequired();
        _ = builder.Property(e => e.RetentionDays).IsRequired();
        _ = builder.Property(e => e.ActionOnExpiry).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.IsStatutoryLocked);
        _ = builder.Property(e => e.LegalBasisNote).HasMaxLength(DataRetentionRule.NoteMaxLength);
        _ = builder.Property(e => e.IsEnabled);

        _ = builder.HasIndex(e => new { e.TenantId, e.ModuleCode }).IsUnique().HasFilter("deleted_at IS NULL");

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
