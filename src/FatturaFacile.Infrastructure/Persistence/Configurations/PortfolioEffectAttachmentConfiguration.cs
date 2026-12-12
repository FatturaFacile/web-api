// <copyright file="PortfolioEffectAttachmentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BillsPortfolio;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PortfolioEffectAttachment"/> to the Laravel table "portfolio_effect_attachments".
/// </summary>
public sealed class PortfolioEffectAttachmentConfiguration : IEntityTypeConfiguration<PortfolioEffectAttachment>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PortfolioEffectAttachment> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("portfolio_effect_attachments");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PortfolioEffectId);
        _ = builder.Property(e => e.Side).HasMaxLength(8).IsRequired();
        _ = builder.Property(e => e.StoragePath).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.OriginalName).HasMaxLength(190).IsRequired();
        _ = builder.Property(e => e.MimeType).HasMaxLength(80).IsRequired();
        _ = builder.Property(e => e.SizeBytes);
        _ = builder.Property(e => e.Sha256).HasMaxLength(64).IsRequired();
        _ = builder.HasOne<PortfolioEffect>().WithMany().HasForeignKey(e => e.PortfolioEffectId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.PortfolioEffectId, e.Side });
    }
}
