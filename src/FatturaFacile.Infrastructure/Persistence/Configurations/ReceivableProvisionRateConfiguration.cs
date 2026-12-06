// <copyright file="ReceivableProvisionRateConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ReceivableProvisionRate"/> to "receivable_provision_rates". The tenant cascades on delete, as in Laravel.
/// </summary>
public sealed class ReceivableProvisionRateConfiguration : IEntityTypeConfiguration<ReceivableProvisionRate>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ReceivableProvisionRate> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("receivable_provision_rates");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.BucketKey).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.RatePercent).HasPrecision(5, 2);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.BucketKey });
    }
}
