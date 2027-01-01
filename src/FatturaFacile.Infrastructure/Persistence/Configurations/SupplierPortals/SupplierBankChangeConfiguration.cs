// <copyright file="SupplierBankChangeConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SupplierPortals;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.SupplierPortals;

/// <summary>Maps <see cref="SupplierBankChange"/> to "sp_bank_change_requests".</summary>
public sealed class SupplierBankChangeConfiguration : IEntityTypeConfiguration<SupplierBankChange>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SupplierBankChange> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sp_bank_change_requests");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.SupplierId);
        _ = builder.Property(e => e.Source).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.RequestedBy);
        _ = builder.Property(e => e.AccountHolder).HasMaxLength(150).IsRequired();
        _ = builder.Property(e => e.Iban).HasMaxLength(34).IsRequired();
        _ = builder.Property(e => e.Bic).HasMaxLength(11);
        _ = builder.Property(e => e.BankName).HasMaxLength(150);
        _ = builder.Property(e => e.PreviousIban).HasMaxLength(34);
        _ = builder.Property(e => e.Reason).HasMaxLength(2000);
        _ = builder.Property(e => e.Status).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.CallbackVerifiedAt);
        _ = builder.Property(e => e.CallbackVerifiedBy);
        _ = builder.Property(e => e.CallbackNote).HasMaxLength(2000);
        _ = builder.Property(e => e.DecidedAt);
        _ = builder.Property(e => e.AppliedAt);
        _ = builder.Property(e => e.RejectionReason).HasMaxLength(2000);
        _ = builder.Property(e => e.Revision).IsConcurrencyToken();
        _ = builder.HasIndex(e => new { e.TenantId, e.SupplierId }).IsUnique().HasFilter("status = 'pending' AND deleted_at IS NULL");
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
