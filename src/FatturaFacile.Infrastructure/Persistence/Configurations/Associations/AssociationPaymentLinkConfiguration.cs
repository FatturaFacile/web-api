// <copyright file="AssociationPaymentLinkConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Associations;

/// <summary>
/// Maps <see cref="AssociationPaymentLink"/> to the assoc_payment_links table.
/// </summary>
public sealed class AssociationPaymentLinkConfiguration : IEntityTypeConfiguration<AssociationPaymentLink>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssociationPaymentLink> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assoc_payment_links");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.Provider).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.ProviderReference).HasMaxLength(100).IsRequired();
        _ = builder.Property(e => e.Amount).HasPrecision(12, 2);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired().IsConcurrencyToken();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<AssociationFeeInstalment>().WithMany().HasForeignKey(e => e.FeeInstalmentId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.ProviderReference).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
    }
}
