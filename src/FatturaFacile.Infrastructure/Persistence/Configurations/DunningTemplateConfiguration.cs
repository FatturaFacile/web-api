// <copyright file="DunningTemplateConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DebtCollection;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="DunningTemplate"/> to the Laravel table "dc_templates".</summary>
public sealed class DunningTemplateConfiguration : IEntityTypeConfiguration<DunningTemplate>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DunningTemplate> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("dc_templates");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Code).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.Locale).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.Jurisdiction).HasMaxLength(2);
        _ = builder.Property(e => e.Subject).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Body).IsRequired();
        _ = builder.HasIndex(e => new { e.TenantId, e.Code, e.Locale });
    }
}
