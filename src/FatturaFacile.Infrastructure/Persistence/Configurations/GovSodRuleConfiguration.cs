// <copyright file="GovSodRuleConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="GovSodRule"/> to "gov_sod_rules".</summary>
public sealed class GovSodRuleConfiguration : IEntityTypeConfiguration<GovSodRule>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<GovSodRule> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("gov_sod_rules");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.LockVersion).IsConcurrencyToken();
        _ = builder.Property(e => e.Code).HasMaxLength(GovSodRule.CodeMaxLength).IsRequired();
        _ = builder.Property(e => e.Title).HasMaxLength(GovRisk.TitleMaxLength).IsRequired();
        _ = builder.Property(e => e.Description).HasMaxLength(GovRisk.TextMaxLength);
        _ = builder.Property(e => e.DutiesA)
            .HasConversion(
                values => JsonSerializer.Serialize(values, JsonSerializerOptions.Default),
                json => JsonSerializer.Deserialize<List<string>>(json, JsonSerializerOptions.Default) ?? new List<string>(),
                new ValueComparer<IList<string>>(
                    (left, right) => left!.SequenceEqual(right!, StringComparer.Ordinal),
                    values => values.Aggregate(0, (hash, v) => HashCode.Combine(hash, v.GetHashCode(StringComparison.Ordinal))),
                    values => values.ToList()));
        _ = builder.Property(e => e.DutiesB)
            .HasConversion(
                values => JsonSerializer.Serialize(values, JsonSerializerOptions.Default),
                json => JsonSerializer.Deserialize<List<string>>(json, JsonSerializerOptions.Default) ?? new List<string>(),
                new ValueComparer<IList<string>>(
                    (left, right) => left!.SequenceEqual(right!, StringComparer.Ordinal),
                    values => values.Aggregate(0, (hash, v) => HashCode.Combine(hash, v.GetHashCode(StringComparison.Ordinal))),
                    values => values.ToList()));
        _ = builder.Property(e => e.Severity).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.IsActive);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.IsActive });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
