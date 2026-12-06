// <copyright file="PurchaseRequestConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Purchases;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PurchaseRequest"/> to "purchase_requests". The requesting user has no foreign key: the identity tables
/// are mapped by Identity, not by this model.
/// </summary>
public sealed class PurchaseRequestConfiguration : IEntityTypeConfiguration<PurchaseRequest>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PurchaseRequest> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("purchase_requests");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(r => r.TenantId);
        _ = builder.Property(r => r.UserId).IsRequired();
        _ = builder.Property(r => r.RequestNumber).HasMaxLength(PurchaseRequest.ShortTextMaxLength).IsRequired();
        _ = builder.Property(r => r.Department).HasMaxLength(PurchaseRequest.ShortTextMaxLength);
        _ = builder.Property(r => r.Status).HasMaxLength(PurchaseRequest.ShortTextMaxLength).IsRequired();
        _ = builder.Property(r => r.TotalEstimated).HasPrecision(18, 2);
        _ = builder.Property(r => r.RequestedDate);
        _ = builder.Property(r => r.Notes);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(r => r.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(r => r.Status);
    }
}
