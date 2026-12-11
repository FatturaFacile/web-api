// <copyright file="RebateContributionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Rebates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="RebateContribution"/> to the Laravel table "rebate_contributions".
/// </summary>
public sealed class RebateContributionConfiguration : IEntityTypeConfiguration<RebateContribution>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RebateContribution> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("rebate_contributions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.AgreementId).IsRequired();
        _ = builder.Property(e => e.Kind).HasMaxLength(16).IsRequired();
        _ = builder.Property(e => e.Description).HasMaxLength(RebateContribution.DescriptionMaxLength).IsRequired();
        _ = builder.Property(e => e.Amount).HasPrecision(15, 2);
        _ = builder.Property(e => e.DueOn).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(12).IsRequired();
        _ = builder.Property(e => e.AccrualId);
        _ = builder.Ignore(e => e.IsPlanned);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<RebateAgreement>().WithMany().HasForeignKey(e => e.AgreementId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.AgreementId, e.Status });
        _ = builder.HasIndex(e => e.CompanyId);
    }
}
