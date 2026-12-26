// <copyright file="OaiSettingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="OaiSetting"/> to "oai_settings".</summary>
public sealed class OaiSettingConfiguration : IEntityTypeConfiguration<OaiSetting>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<OaiSetting> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("oai_settings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.Environment).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.ApiToken);
        _ = builder.Property(e => e.WebhookSlug).HasMaxLength(80).IsRequired();
        _ = builder.Property(e => e.WebhookSecret).IsRequired();
        _ = builder.Property(e => e.EnabledCountries).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.ConnectionStatus).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.LastConnectionMessage).HasMaxLength(400);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.WebhookSlug).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.CompanyId });
    }
}
