// <copyright file="CustomerSubledgerItemConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="CustomerSubledgerItem"/> to "customer_ledger". The journal is a later slice, so "journal_entry_id" is not a
/// foreign key yet.
/// </summary>
public sealed class CustomerSubledgerItemConfiguration : IEntityTypeConfiguration<CustomerSubledgerItem>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CustomerSubledgerItem> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("customer_ledger");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(i => i.TenantId);
        _ = builder.Property(i => i.CompanyId);
        _ = builder.Property(i => i.CustomerId).IsRequired();
        _ = builder.Property(i => i.JournalEntryId).IsRequired();
        _ = builder.Property(i => i.PostingDate);
        _ = builder.Property(i => i.DueDate);
        _ = builder.Property(i => i.OriginalAmount).HasPrecision(18, 4);
        _ = builder.Property(i => i.OpenAmount).HasPrecision(18, 4);
        _ = builder.Property(i => i.Currency).HasMaxLength(SubledgerStatuses.CurrencyLength).IsRequired();
        _ = builder.Property(i => i.Status).HasMaxLength(SubledgerStatuses.MaxLength).IsRequired();
        _ = builder.Property(i => i.DunningLevel);
        _ = builder.Property(i => i.LastDunningDate);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(i => i.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(i => i.CompanyId);
        _ = builder.HasIndex(i => new { i.TenantId, i.CustomerId, i.Status });
        _ = builder.HasIndex(i => new { i.TenantId, i.DueDate });
    }
}
