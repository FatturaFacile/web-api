// <copyright file="RebateAccrualLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Rebates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="RebateAccrualLine"/> to the Laravel table "rebate_accrual_lines".
/// </summary>
public sealed class RebateAccrualLineConfiguration : IEntityTypeConfiguration<RebateAccrualLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RebateAccrualLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("rebate_accrual_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.AccrualRunId).IsRequired();
        _ = builder.Property(e => e.PassiveInvoiceId);
        _ = builder.Property(e => e.InvoiceNumber).HasMaxLength(255);
        _ = builder.Property(e => e.DocumentType).HasMaxLength(10);
        _ = builder.Property(e => e.InvoiceDate);
        _ = builder.Property(e => e.NetAmount).HasPrecision(15, 2);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<RebateAccrualRun>().WithMany().HasForeignKey(e => e.AccrualRunId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.AccrualRunId });
        _ = builder.HasIndex(e => e.CompanyId);
    }
}
