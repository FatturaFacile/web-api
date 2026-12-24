// <copyright file="TaxPain001ExportConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.TaxPayments;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="TaxPain001Export"/> to the tpc_pain001_exports table.</summary>
public sealed class TaxPain001ExportConfiguration : IEntityTypeConfiguration<TaxPain001Export>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TaxPain001Export> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("tpc_pain001_exports");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ScheduleId);
        _ = builder.Property(e => e.TransactionsCount);
        _ = builder.Property(e => e.MessageId).HasMaxLength(35).IsRequired();
        _ = builder.Property(e => e.SchemaVersion).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.InstallmentIds).IsRequired();
        _ = builder.Property(e => e.XmlContent).IsRequired();
        _ = builder.Property(e => e.XmlHash).HasMaxLength(64).IsRequired();
        _ = builder.Property(e => e.ControlSum).HasPrecision(15, 2);
        _ = builder.HasOne<TaxSwissSchedule>().WithMany().HasForeignKey(e => e.ScheduleId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.ScheduleId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
