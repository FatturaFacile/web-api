// <copyright file="RebateAgreementConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Rebates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="RebateAgreement"/> to the Laravel table "rebate_agreements".
/// </summary>
public sealed class RebateAgreementConfiguration : IEntityTypeConfiguration<RebateAgreement>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RebateAgreement> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("rebate_agreements");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.Code).HasMaxLength(RebateAgreement.CodeMaxLength).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(RebateAgreement.NameMaxLength).IsRequired();
        _ = builder.Property(e => e.Direction).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.ContactId).IsRequired();
        _ = builder.Property(e => e.TierMode).HasMaxLength(12).IsRequired();
        _ = builder.Property(e => e.StartsOn).IsRequired();
        _ = builder.Property(e => e.EndsOn).IsRequired();
        _ = builder.Property(e => e.Currency).HasMaxLength(RebateAgreement.CurrencyLength).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(12).IsRequired();
        _ = builder.Property(e => e.Notes);
        _ = builder.Property(e => e.SupplierContractId);
        _ = builder.Property(e => e.RebateType).HasMaxLength(24).IsRequired();
        _ = builder.Property(e => e.FixedBonusTarget).HasPrecision(15, 2);
        _ = builder.Property(e => e.FixedBonusAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.AccrualFrequency).HasMaxLength(12).IsRequired();
        _ = builder.Property(e => e.AccrualAccountId);
        _ = builder.Property(e => e.IncomeAccountId);
        _ = builder.Property(e => e.Version);
        _ = builder.Property(e => e.LockVersion).IsConcurrencyToken();
        _ = builder.Ignore(e => e.IsDraft);
        _ = builder.Ignore(e => e.IsPurchase);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.ContactId });
        _ = builder.HasIndex(e => new { e.TenantId, e.Code });
        _ = builder.HasIndex(e => e.SupplierContractId);
        _ = builder.HasIndex(e => e.CompanyId);
    }
}
