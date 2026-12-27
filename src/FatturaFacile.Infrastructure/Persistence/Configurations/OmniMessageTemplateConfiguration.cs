// <copyright file="OmniMessageTemplateConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.OmnichannelMessaging;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="OmniMessageTemplate"/> to "omni_message_templates".</summary>
public sealed class OmniMessageTemplateConfiguration : IEntityTypeConfiguration<OmniMessageTemplate>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<OmniMessageTemplate> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("omni_message_templates");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.TemplateCode).HasMaxLength(80).IsRequired();
        _ = builder.Property(e => e.ExternalTemplateName).HasMaxLength(120);
        _ = builder.Property(e => e.Category).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.LocaleCode).HasMaxLength(8).IsRequired();
        _ = builder.Property(e => e.HeaderMediaType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.BodyText).HasMaxLength(1024).IsRequired();
        _ = builder.Property(e => e.PlaceholdersJson);
        _ = builder.Property(e => e.ButtonsJson);
        _ = builder.Property(e => e.ApprovalStatus).HasMaxLength(20).IsRequired();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<OmniMessagingAccount>().WithMany().HasForeignKey(e => e.AccountId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.AccountId, e.TemplateCode, e.LocaleCode }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
