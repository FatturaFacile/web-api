// <copyright file="FxAccountTemplateConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FxHedging;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="FxAccountTemplate"/> to the Laravel table "fxh_account_templates".</summary>
public sealed class FxAccountTemplateConfiguration : IEntityTypeConfiguration<FxAccountTemplate>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<FxAccountTemplate> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("fxh_account_templates");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Jurisdiction).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.Role).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.StatementReference).HasMaxLength(160).IsRequired();
        _ = builder.Property(e => e.SuggestedCode).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.LabelKey).HasMaxLength(80).IsRequired();
        _ = builder.HasIndex(e => new { e.Jurisdiction, e.Role }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.Jurisdiction });
    }
}
