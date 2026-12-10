// <copyright file="PayslipDocumentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Mobile;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps the documents of the employee drawer (table "payslip_documents").
/// </summary>
public sealed class PayslipDocumentConfiguration : IEntityTypeConfiguration<PayslipDocument>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PayslipDocument> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("payslip_documents");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.DocumentType).HasMaxLength(32).IsRequired();
        _ = builder.Property(e => e.PeriodYear);
        _ = builder.Property(e => e.PeriodMonth);
        _ = builder.Property(e => e.Title).HasMaxLength(PayslipDocument.TitleMaxLength).IsRequired();
        _ = builder.Property(e => e.FilePath).HasMaxLength(512).IsRequired();
        _ = builder.Property(e => e.Country).HasMaxLength(2);
        _ = builder.Property(e => e.PublishedAt);
        _ = builder.Property(e => e.ReadAt);
        _ = builder.Property(e => e.ReadIp).HasMaxLength(64);
        _ = builder.Property(e => e.ReadDeviceId).HasMaxLength(MobileDeviceSession.DeviceTextMaxLength);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.UserId, e.PeriodYear }).HasDatabaseName("pd_user_period_idx");
    }
}
