// <copyright file="CguLedgerEntryConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BondedWarehouses;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.BondedWarehouses;

/// <summary>
/// Mapping of <see cref="CguLedgerEntry"/>.
/// </summary>
public sealed class CguLedgerEntryConfiguration : IEntityTypeConfiguration<CguLedgerEntry>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CguLedgerEntry> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("customs_cgu_guarantee_ledger");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ReferenceType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.MovementDirection).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.DutyAmount).HasPrecision(16, 2);
        _ = builder.Property(e => e.VatAmount).HasPrecision(16, 2);
        _ = builder.Property(e => e.TotalCguDelta).HasPrecision(16, 2);
        _ = builder.Property(e => e.RunningUtilizedBalance).HasPrecision(16, 2);
        _ = builder.Property(e => e.RemainingPlafond).HasPrecision(16, 2);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<CustomsWarehouseAuthorization>().WithMany().HasForeignKey(e => e.AuthorizationId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(e => new { e.TenantId, e.AuthorizationId, e.RecordedAt });
    }
}
