// <copyright file="InvoiceExpectedCollectionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Forecasting;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="InvoiceExpectedCollection"/>.</summary>
public sealed class InvoiceExpectedCollectionConfiguration : IEntityTypeConfiguration<InvoiceExpectedCollection>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<InvoiceExpectedCollection> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.ToTable("invoice_expected_collections");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.InvoiceId);
        _ = builder.Property(e => e.CustomerId);
        _ = builder.Property(e => e.DueDate);
        _ = builder.Property(e => e.ExpectedCollectionDate);
        _ = builder.Property(e => e.EarliestCollectionDate);
        _ = builder.Property(e => e.LatestCollectionDate);
        _ = builder.Property(e => e.OpenAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.CalculatedAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.InvoiceId });

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
