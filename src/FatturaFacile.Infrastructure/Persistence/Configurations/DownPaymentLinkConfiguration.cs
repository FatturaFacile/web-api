// <copyright file="DownPaymentLinkConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DownPayments;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="DownPaymentLink"/> to the Laravel table "down_payment_links".
/// </summary>
public sealed class DownPaymentLinkConfiguration : IEntityTypeConfiguration<DownPaymentLink>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DownPaymentLink> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("down_payment_links");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.ChainId).IsRequired();
        _ = builder.Property(e => e.SourceType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.SourceId).IsRequired();
        _ = builder.Property(e => e.InstallmentId);
        _ = builder.Property(e => e.LinkType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.DocumentId);
        _ = builder.Property(e => e.DocumentNumber).HasMaxLength(60);
        _ = builder.Property(e => e.DocumentDate);
        _ = builder.Property(e => e.ParentLinkId);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.NetAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.VatAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.GrossAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.CreditedGrossAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.SettledGrossAmount).HasPrecision(18, 2);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<DownPaymentChain>().WithMany().HasForeignKey(e => e.ChainId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.ChainId);
        _ = builder.HasIndex(e => e.DocumentId);
        _ = builder.HasIndex(e => e.LinkType);
        _ = builder.HasIndex(e => e.Status);
    }
}
