// <copyright file="RecEmailTemplateConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="RecruitingEmailTemplate"/> to the rec_email_templates table.</summary>
public sealed class RecEmailTemplateConfiguration : IEntityTypeConfiguration<RecruitingEmailTemplate>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RecruitingEmailTemplate> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("rec_email_templates");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Stage).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Locale).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.Subject).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Body).IsRequired();
        _ = builder.Property(e => e.IsEnabled);
        _ = builder.HasIndex(e => new { e.TenantId, e.Stage, e.Locale }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
