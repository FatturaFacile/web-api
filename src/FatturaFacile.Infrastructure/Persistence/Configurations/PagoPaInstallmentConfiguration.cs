// <copyright file="PagoPaInstallmentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PagoPaInstallment"/> to the pagopa_installments table.</summary>
public sealed class PagoPaInstallmentConfiguration : IEntityTypeConfiguration<PagoPaInstallment>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PagoPaInstallment> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("pagopa_installments");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.DebtPositionId);
        _ = builder.Property(e => e.InstallmentNumber);
        _ = builder.Property(e => e.Iuv).HasMaxLength(35).IsRequired();
        _ = builder.Property(e => e.NoticeNumber).HasMaxLength(18).IsRequired();
        _ = builder.Property(e => e.AmountCents);
        _ = builder.Property(e => e.PaidAmountCents);
        _ = builder.Property(e => e.DueDate);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.TransferBreakdown);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<PagoPaDebtPosition>().WithMany().HasForeignKey(e => e.DebtPositionId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Iuv }).HasDatabaseName("pagopainst_iuv_idx");
    }
}
