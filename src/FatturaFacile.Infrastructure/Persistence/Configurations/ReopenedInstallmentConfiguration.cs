// <copyright file="ReopenedInstallmentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CollectionRemittances;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ReopenedInstallment"/> to the Laravel table "collection_reopened_installments".
/// </summary>
public sealed class ReopenedInstallmentConfiguration : IEntityTypeConfiguration<ReopenedInstallment>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ReopenedInstallment> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("collection_reopened_installments");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.OriginalInstallmentId);
        _ = builder.Property(e => e.InvoiceId);
        _ = builder.Property(e => e.CustomerId);
        _ = builder.Property(e => e.DueDate);
        _ = builder.Property(e => e.Amount).HasPrecision(16, 2);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.HasIndex(e => new { e.TenantId, e.OriginalInstallmentId });
    }
}
