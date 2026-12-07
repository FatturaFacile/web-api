// <copyright file="ConsolidationAcquisitionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ConsolidationAcquisition"/> to the Laravel table "gl_consolidation_acquisitions": the acquisitions go with their group.
/// </summary>
public sealed class ConsolidationAcquisitionConfiguration : IEntityTypeConfiguration<ConsolidationAcquisition>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ConsolidationAcquisition> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("gl_consolidation_acquisitions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(a => a.TenantId);
        _ = builder.Property(a => a.GroupId).IsRequired();
        _ = builder.Property(a => a.MemberTenantId).IsRequired();
        _ = builder.Property(a => a.AcquisitionDate);
        _ = builder.Property(a => a.Cost).HasPrecision(18, ConsolidationAcquisition.Decimals);
        _ = builder.Property(a => a.NetAssetsAtAcquisition).HasPrecision(18, ConsolidationAcquisition.Decimals);
        _ = builder.Property(a => a.AcquiredPercentage).HasPrecision(18, ConsolidationAcquisition.Decimals);
        _ = builder.Property(a => a.RecogniseDeferredTax);
        _ = builder.Property(a => a.DeferredTaxRate).HasPrecision(18, ConsolidationAcquisition.Decimals);
        _ = builder.Property(a => a.InputCurrency).HasMaxLength(ConsolidationGroup.CurrencyLength);
        _ = builder.Property(a => a.ExpectedFutureCharges).HasPrecision(18, ConsolidationAcquisition.Decimals);
        _ = builder.Property(a => a.ProvisionReleaseYears);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(a => a.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ConsolidationGroup>().WithMany().HasForeignKey(a => a.GroupId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(a => a.TenantId);
        _ = builder.HasIndex(a => new { a.GroupId, a.AcquisitionDate });
    }
}
