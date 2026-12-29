// <copyright file="ChildcareMonthlyBillConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Childcare;

/// <summary>Maps <see cref="ChildcareMonthlyBill"/> to the cc_monthly_bills table.</summary>
public sealed class ChildcareMonthlyBillConfiguration : IEntityTypeConfiguration<ChildcareMonthlyBill>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ChildcareMonthlyBill> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("cc_monthly_bills");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.Property(e => e.Period).HasMaxLength(7).IsRequired();
        _ = builder.Property(e => e.GrossAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.SubsidyAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.NetAmount).HasPrecision(15, 2);
        _ = builder.HasOne<ChildcareChild>().WithMany().HasForeignKey(e => e.ChildId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<ChildcareSubsidyRule>().WithMany().HasForeignKey(e => e.SubsidyRuleId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<Invoice>().WithMany().HasForeignKey(e => e.InvoiceId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => new { e.ChildId, e.Period }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.Period });
    }
}
