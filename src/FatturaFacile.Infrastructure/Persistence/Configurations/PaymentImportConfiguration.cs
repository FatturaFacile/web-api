// <copyright file="PaymentImportConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PaymentImport"/> to "payment_imports".
/// </summary>
public sealed class PaymentImportConfiguration : IEntityTypeConfiguration<PaymentImport>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PaymentImport> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("payment_imports");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(i => i.TenantId);
        _ = builder.Property(i => i.UserId);
        _ = builder.Property(i => i.FileName).HasMaxLength(PaymentImport.FileNameMaxLength).IsRequired();
        _ = builder.Property(i => i.Format).HasMaxLength(20).IsRequired();
        _ = builder.Property(i => i.TotalEntries);
        _ = builder.Property(i => i.MatchedEntries);
        _ = builder.Property(i => i.DuplicateEntries);
        _ = builder.Property(i => i.TotalFees).HasPrecision(18, 2);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(i => i.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(i => i.UserId);
    }
}
