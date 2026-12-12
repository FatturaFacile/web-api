// <copyright file="CashRegisterConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Treasury;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="CashRegister"/> to the Laravel table "treasury_cash_registers". The code is unique in the tenant.
/// </summary>
public sealed class CashRegisterConfiguration : IEntityTypeConfiguration<CashRegister>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CashRegister> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("treasury_cash_registers");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Code).HasMaxLength(CashRegister.CodeMaxLength).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(CashRegister.NameMaxLength).IsRequired();
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.GlAccountId).IsRequired();
        _ = builder.Property(e => e.OpeningBalance).HasPrecision(15, 2);
        _ = builder.Property(e => e.CurrentBalance).HasPrecision(15, 2);
        _ = builder.Property(e => e.LastClosedDate);
        _ = builder.Property(e => e.IsActive);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<LedgerAccount>().WithMany().HasForeignKey(e => e.GlAccountId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
