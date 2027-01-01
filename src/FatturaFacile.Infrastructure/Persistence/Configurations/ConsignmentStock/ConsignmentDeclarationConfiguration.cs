// <copyright file="ConsignmentDeclarationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ConsignmentStock;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.ConsignmentStock;

/// <summary>
/// Mapping of <see cref="ConsignmentDeclaration"/>.
/// </summary>
public sealed class ConsignmentDeclarationConfiguration : IEntityTypeConfiguration<ConsignmentDeclaration>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ConsignmentDeclaration> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("consignment_stock_declarations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.DeclarationType).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.GeneratedDocumentType).HasMaxLength(30);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Notes).HasMaxLength(2000);
        _ = builder.Property(e => e.ConsumedLinesJson).IsRequired();
        _ = builder.Property(e => e.TotalNet).HasPrecision(16, 2);
        _ = builder.Property(e => e.TotalGross).HasPrecision(16, 2);
        _ = builder.HasOne<ConsignmentAgreement>().WithMany().HasForeignKey(e => e.AgreementId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.AgreementId, e.PeriodDate });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
