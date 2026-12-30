// <copyright file="CustomsServiceDiscountConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CustomsServiceDiscount"/> to the customs_service_discounts table.</summary>
public sealed class CustomsServiceDiscountConfiguration : IEntityTypeConfiguration<CustomsServiceDiscount>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CustomsServiceDiscount> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("customs_service_discounts");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ContactId);
        _ = builder.Property(e => e.ServiceType).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.DiscountPercent).HasPrecision(5, 2);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(e => e.ContactId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.ContactId, e.ServiceType }).IsUnique();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
