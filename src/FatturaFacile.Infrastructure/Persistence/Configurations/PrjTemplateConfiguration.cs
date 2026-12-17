// <copyright file="PrjTemplateConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PrjTemplate"/>.</summary>
public sealed class PrjTemplateConfiguration : IEntityTypeConfiguration<PrjTemplate>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PrjTemplate> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("prj_templates");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.Code).HasMaxLength(50).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Description).HasMaxLength(5000);
        _ = builder.Property(e => e.Structure).IsRequired();
        _ = builder.Property(e => e.IsActive);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code });
    }
}
