// <copyright file="QuoteApprovalTierConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="QuoteApprovalTier"/> to "quote_approval_tiers".
/// </summary>
public sealed class QuoteApprovalTierConfiguration : IEntityTypeConfiguration<QuoteApprovalTier>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<QuoteApprovalTier> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("quote_approval_tiers");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(t => t.TenantId);
        _ = builder.Property(t => t.Level);
        _ = builder.Property(t => t.Name).HasMaxLength(QuoteApprovalTier.NameMaxLength).IsRequired();
        _ = builder.Property(t => t.ApproverRole).HasMaxLength(QuoteApprovalTier.RoleMaxLength).IsRequired();
        _ = builder.Property(t => t.MaxLineDiscountPercent).HasPrecision(8, 2);
        _ = builder.Property(t => t.MaxGlobalDiscountPercent).HasPrecision(8, 2);
        _ = builder.Property(t => t.MinMarginPercent).HasPrecision(8, 2);
        _ = builder.Property(t => t.IsActive);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(t => t.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(t => new { t.TenantId, t.Level });
    }
}
