// <copyright file="ReceivableProvisionPostingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ReceivableProvisionPosting"/> to "receivable_provision_postings". The tenant cascades on delete, as in Laravel.
/// </summary>
public sealed class ReceivableProvisionPostingConfiguration : IEntityTypeConfiguration<ReceivableProvisionPosting>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ReceivableProvisionPosting> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("receivable_provision_postings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.AsOf);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.TotalProvision).HasPrecision(18, 2);
        _ = builder.Property(e => e.PreviousProvision).HasPrecision(18, 2);
        _ = builder.Property(e => e.AdjustmentAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.JournalEntryId);
        _ = builder.Property(e => e.Breakdown);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.AsOf });
    }
}
