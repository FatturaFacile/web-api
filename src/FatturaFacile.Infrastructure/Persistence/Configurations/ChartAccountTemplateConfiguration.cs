// <copyright file="ChartAccountTemplateConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ChartAccountTemplate"/> to "gl_coa_templates".
/// </summary>
public sealed class ChartAccountTemplateConfiguration : IEntityTypeConfiguration<ChartAccountTemplate>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ChartAccountTemplate> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("gl_coa_templates");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(t => t.TenantId);
        _ = builder.Property(t => t.Key).HasMaxLength(ChartAccountTemplate.CodeMaxLength).IsRequired();
        _ = builder.Property(t => t.Standard).HasMaxLength(ChartAccountTemplate.CodeMaxLength).IsRequired();
        _ = builder.Property(t => t.Country).HasMaxLength(ChartAccountTemplate.CodeMaxLength).IsRequired();
        _ = builder.Property(t => t.Currency).HasMaxLength(ChartAccountTemplate.CodeMaxLength).IsRequired();
        _ = builder.Property(t => t.TextsJson).HasColumnName("texts").IsRequired();
        _ = builder.Property(t => t.NodesJson).HasColumnName("nodes").IsRequired();
        _ = builder.Property(t => t.DefaultMappingsJson).HasColumnName("default_mappings");
        _ = builder.Property(t => t.IsActive);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(t => t.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(t => new { t.TenantId, t.Key }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
