// <copyright file="TaxSwissScheduleConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.TaxPayments;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="TaxSwissSchedule"/> to the tpc_swiss_schedules table.</summary>
public sealed class TaxSwissScheduleConfiguration : IEntityTypeConfiguration<TaxSwissSchedule>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TaxSwissSchedule> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("tpc_swiss_schedules");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.TaxYear);
        _ = builder.Property(e => e.SyncedOn);
        _ = builder.Property(e => e.LastPain001ExportId);
        _ = builder.Property(e => e.CantonCode).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.AuthorityLevel).HasMaxLength(50).IsRequired();
        _ = builder.Property(e => e.VatMethod).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.YtdProfit).HasPrecision(15, 2);
        _ = builder.Property(e => e.YtdCapital).HasPrecision(15, 2);
        _ = builder.Property(e => e.PaidAdvancesTotal).HasPrecision(15, 2);
        _ = builder.Property(e => e.EstimatedFinalTaxLiability).HasPrecision(15, 2);
        _ = builder.Property(e => e.EstimatedBalanceDelta).HasPrecision(15, 2);
        _ = builder.Property(e => e.RemunerativeInterest).HasPrecision(15, 2);
        _ = builder.Property(e => e.DefaultInterest).HasPrecision(15, 2);
        _ = builder.Property(e => e.CalculatedInterestDelta).HasPrecision(15, 2);
        _ = builder.Property(e => e.CompensatoryInterestRate).HasPrecision(8, 4);
        _ = builder.Property(e => e.DefaultInterestRate).HasPrecision(8, 4);
        _ = builder.HasIndex(e => new { e.TenantId, e.TaxYear, e.CantonCode, e.AuthorityLevel, e.VatMethod }).IsUnique();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
