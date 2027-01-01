// <copyright file="ConsignmentAgreementConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ConsignmentStock;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.ConsignmentStock;

/// <summary>
/// Mapping of <see cref="ConsignmentAgreement"/>.
/// </summary>
public sealed class ConsignmentAgreementConfiguration : IEntityTypeConfiguration<ConsignmentAgreement>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ConsignmentAgreement> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("consignment_stock_agreements");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.AgreementNumber).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Direction).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.AgreementType).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.FiscalJurisdiction).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.MinStockThreshold).HasPrecision(16, 4);
        _ = builder.Property(e => e.MaxStockThreshold).HasPrecision(16, 4);
        _ = builder.HasIndex(e => new { e.TenantId, e.AgreementNumber }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.PartnerId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
