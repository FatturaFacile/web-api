// <copyright file="DailyCorrispettiviClosureConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FiscalPrinters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>The mapping of <see cref="DailyCorrispettiviClosure"/>.</summary>
public sealed class DailyCorrispettiviClosureConfiguration : IEntityTypeConfiguration<DailyCorrispettiviClosure>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DailyCorrispettiviClosure> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("daily_corrispettivi_closures");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.FiscalDeviceId);
        _ = builder.Property(e => e.ClosureDate);
        _ = builder.Property(e => e.ZReportNumber);
        _ = builder.Property(e => e.ReceiptsCount);
        _ = builder.Property(e => e.VoidsCount);
        _ = builder.Property(e => e.ReturnsCount);
        _ = builder.Property(e => e.TotalCash).HasPrecision(15, 2);
        _ = builder.Property(e => e.TotalElectronicPayment).HasPrecision(15, 2);
        _ = builder.Property(e => e.TotalAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.TotalVatBreakdownJson);
        _ = builder.Property(e => e.RawZXmlPayload);
        _ = builder.Property(e => e.AdeTransmissionId).HasMaxLength(100);
        _ = builder.Property(e => e.TransmissionStatus).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.RejectionReason).HasMaxLength(500);
        _ = builder.Property(e => e.CorrispettiviRegisterEntryId);
        _ = builder.Property(e => e.JournalEntryId);
        _ = builder.Property(e => e.ClosedByUserId);
        _ = builder.Property(e => e.ClosedAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.FiscalDeviceId, e.ClosureDate }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
