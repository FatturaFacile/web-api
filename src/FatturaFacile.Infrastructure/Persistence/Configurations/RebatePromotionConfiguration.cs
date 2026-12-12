// <copyright file="RebatePromotionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Rebates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="RebatePromotion"/> to the Laravel table "rebate_promotions".
/// </summary>
public sealed class RebatePromotionConfiguration : IEntityTypeConfiguration<RebatePromotion>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RebatePromotion> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("rebate_promotions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.Code).HasMaxLength(RebatePromotion.CodeMaxLength).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(RebatePromotion.NameMaxLength).IsRequired();
        _ = builder.Property(e => e.DiscountType).HasMaxLength(16).IsRequired();
        _ = builder.Property(e => e.DiscountValue).HasPrecision(15, 4);
        _ = builder.Property(e => e.ProductId);
        _ = builder.Property(e => e.ContactId);
        _ = builder.Property(e => e.MinQuantity).HasPrecision(12, 4);
        _ = builder.Property(e => e.StartsOn).IsRequired();
        _ = builder.Property(e => e.EndsOn).IsRequired();
        _ = builder.Property(e => e.IsActive);
        _ = builder.Property(e => e.Notes).HasMaxLength(RebatePromotion.NotesMaxLength);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.StartsOn, e.EndsOn });
        _ = builder.HasIndex(e => new { e.TenantId, e.Code });
        _ = builder.HasIndex(e => e.ProductId);
        _ = builder.HasIndex(e => e.ContactId);
        _ = builder.HasIndex(e => e.CompanyId);
    }
}
