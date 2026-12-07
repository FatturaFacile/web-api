// <copyright file="SwissVatReturnConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SwissVat;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SwissVatReturn"/> to the Laravel table "swiss_vat_returns": the Swiss VAT return of one period.
/// </summary>
public sealed class SwissVatReturnConfiguration : IEntityTypeConfiguration<SwissVatReturn>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SwissVatReturn> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("swiss_vat_returns");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.FiscalYear);
        _ = builder.Property(e => e.PeriodType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.PeriodNumber);
        _ = builder.Property(e => e.PeriodLabel).HasMaxLength(SwissVatReturn.PeriodLabelMaxLength).IsRequired();
        _ = builder.Property(e => e.PeriodFrom);
        _ = builder.Property(e => e.PeriodTo);
        _ = builder.Property(e => e.AccountingMethod).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.ConsiderationBasis).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Box200TotalTurnover).HasColumnName("box_200_total_turnover").HasPrecision(18, 2);
        _ = builder.Property(e => e.Box289TotalDeductions).HasColumnName("box_289_total_deductions").HasPrecision(18, 2);
        _ = builder.Property(e => e.Box299TaxableTurnover).HasColumnName("box_299_taxable_turnover").HasPrecision(18, 2);
        _ = builder.Property(e => e.Box399TotalOutputTax).HasColumnName("box_399_total_output_tax").HasPrecision(18, 2);
        _ = builder.Property(e => e.Box479TotalInputTax).HasColumnName("box_479_total_input_tax").HasPrecision(18, 2);
        _ = builder.Property(e => e.Box500PayableAmount).HasColumnName("box_500_payable_amount").HasPrecision(18, 2);
        _ = builder.Property(e => e.Box510CreditAmount).HasColumnName("box_510_credit_amount").HasPrecision(18, 2);
        _ = builder.Property(e => e.GrossTurnover).HasPrecision(18, 2);
        _ = builder.Property(e => e.InvoicedVatTotal).HasPrecision(18, 2);
        _ = builder.Property(e => e.ForfeitedInputVat).HasPrecision(18, 2);
        _ = builder.Property(e => e.SssRevenueAdjustment).HasPrecision(18, 2);
        _ = builder.Property(e => e.BezugsteuerBase).HasPrecision(18, 2);
        _ = builder.Property(e => e.BezugsteuerTax).HasPrecision(18, 2);
        _ = builder.Property(e => e.AdjustmentsBox410).HasColumnName("adjustments_box_410").HasPrecision(18, 2);
        _ = builder.Property(e => e.AdjustmentsBox415).HasColumnName("adjustments_box_415").HasPrecision(18, 2);
        _ = builder.Property(e => e.AdjustmentsBox420).HasColumnName("adjustments_box_420").HasPrecision(18, 2);
        _ = builder.Property(e => e.AfcBoxesJson).HasColumnName("afc_boxes").IsRequired();
        _ = builder.Property(e => e.QuadraturaPassed);
        _ = builder.Property(e => e.QuadraturaReportJson).HasColumnName("quadratura_report");
        _ = builder.Property(e => e.ReconciliationLinesJson).HasColumnName("reconciliation_lines");
        _ = builder.Property(e => e.FinalizedAt);
        _ = builder.Property(e => e.FinalizedBy);
        _ = builder.Property(e => e.SubmittedAt);
        _ = builder.Property(e => e.SuissetaxReference).HasMaxLength(SwissVatReturn.ReferenceMaxLength);
        _ = builder.Ignore(e => e.IsLocked);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.FiscalYear, e.PeriodType, e.PeriodNumber });
    }
}
