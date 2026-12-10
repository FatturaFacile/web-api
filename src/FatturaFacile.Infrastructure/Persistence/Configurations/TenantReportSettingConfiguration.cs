// <copyright file="TenantReportSettingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Reports;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="TenantReportSetting"/> to the Laravel table "tenant_report_settings": one row per company.
/// </summary>
public sealed class TenantReportSettingConfiguration : IEntityTypeConfiguration<TenantReportSetting>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TenantReportSetting> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("tenant_report_settings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(s => s.TenantId);
        _ = builder.Property(s => s.Timezone).HasMaxLength(64).IsRequired();
        _ = builder.Property(s => s.DefaultFrequency).HasMaxLength(20).IsRequired();
        _ = builder.Property(s => s.DefaultSendTime).HasMaxLength(5).IsRequired();
        _ = builder.Property(s => s.SenderName).HasMaxLength(160);
        _ = builder.Property(s => s.SenderEmail).HasMaxLength(190);
        _ = builder.Property(s => s.LogoUrl).HasMaxLength(500);
        _ = builder.Property(s => s.PrimaryColor).HasMaxLength(7).IsRequired();
        _ = builder.Property(s => s.SecondaryColor).HasMaxLength(7).IsRequired();
        _ = builder.Property(s => s.CustomHeaderHtml).HasMaxLength(5000);
        _ = builder.Property(s => s.CustomFooterHtml).HasMaxLength(5000);
        _ = builder.Property(s => s.RateLimitPerHour);
        _ = builder.Ignore(s => s.EnabledModules);
        _ = builder.Property<List<string>>("_enabledModules")
            .HasColumnName("enabled_modules")
            .HasConversion(JsonColumnConversions.StringListConverter, JsonColumnConversions.StringListComparer);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(s => s.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(s => s.TenantId).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
