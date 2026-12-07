// <copyright file="ConsolidationGoodwillImpairmentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ConsolidationGoodwillImpairment"/> to the Laravel table "gl_consolidation_goodwill_impairments": the impairments go with
/// their acquisition.
/// </summary>
public sealed class ConsolidationGoodwillImpairmentConfiguration : IEntityTypeConfiguration<ConsolidationGoodwillImpairment>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ConsolidationGoodwillImpairment> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("gl_consolidation_goodwill_impairments");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(i => i.TenantId);
        _ = builder.Property(i => i.AcquisitionId).IsRequired();
        _ = builder.Property(i => i.FiscalYear);
        _ = builder.Property(i => i.Amount).HasPrecision(18, ConsolidationAcquisition.Decimals);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(i => i.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ConsolidationAcquisition>().WithMany().HasForeignKey(i => i.AcquisitionId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(i => i.TenantId);
        _ = builder.HasIndex(i => new { i.AcquisitionId, i.FiscalYear });
    }
}
