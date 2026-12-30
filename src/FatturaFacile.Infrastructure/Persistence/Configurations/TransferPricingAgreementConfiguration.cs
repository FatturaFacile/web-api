// <copyright file="TransferPricingAgreementConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.TransferPricing;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="TransferPricingAgreement"/> to "tp_intercompany_agreements".</summary>
public sealed class TransferPricingAgreementConfiguration : IEntityTypeConfiguration<TransferPricingAgreement>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TransferPricingAgreement> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("tp_intercompany_agreements");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(a => a.TenantId);
        _ = builder.Property(a => a.GroupId);
        _ = builder.Property(a => a.ProviderCompanyId);
        _ = builder.Property(a => a.ProviderTenantId);
        _ = builder.Property(a => a.RecipientCompanyId);
        _ = builder.Property(a => a.RecipientTenantId);
        _ = builder.Property(a => a.RecipientContactId);
        _ = builder.Property(a => a.ContractCode).HasMaxLength(40).IsRequired();
        _ = builder.Property(a => a.Title).HasMaxLength(200).IsRequired();
        _ = builder.Property(a => a.ServiceCategory).HasMaxLength(24).IsRequired();
        _ = builder.Property(a => a.TpMethod).HasMaxLength(20).IsRequired();
        _ = builder.Property(a => a.MarkupPercentage).HasPrecision(7, 4);
        _ = builder.Property(a => a.AllocationDriver).HasMaxLength(20).IsRequired();
        _ = builder.Property(a => a.DriverCertifiedValues)
            .HasConversion(
                value => value == null ? null : JsonSerializer.Serialize(value, JsonSerializerOptions.Default),
                json => json == null ? null : JsonSerializer.Deserialize<DriverCertification>(json, JsonSerializerOptions.Default),
                new ValueComparer<DriverCertification?>(
                    (left, right) => left == right,
                    value => value == null ? 0 : value.GetHashCode(),
                    value => value));
        _ = builder.Property(a => a.BenefitTestDescription);
        _ = builder.Property(a => a.BenefitTestVerified);
        _ = builder.Property(a => a.BenefitTestChecklist).HasJsonListConversion();
        _ = builder.Property(a => a.SharedCostCenterIds).HasJsonListConversion();
        _ = builder.Property(a => a.ClassificationRules).HasJsonListConversion();
        _ = builder.Property(a => a.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(a => a.VatRate).HasPrecision(5, 2);
        _ = builder.Property(a => a.JurisdictionAxis).HasMaxLength(12).IsRequired();
        _ = builder.Property(a => a.EffectiveFrom);
        _ = builder.Property(a => a.EffectiveTo);
        _ = builder.Property(a => a.Status).HasMaxLength(12).IsRequired();
        _ = builder.Property(a => a.ContractAttachmentPath).HasMaxLength(500);
        _ = builder.Property(a => a.Notes);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(a => a.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(a => new { a.TenantId, a.ContractCode }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(a => new { a.TenantId, a.Status });
        _ = builder.HasIndex(a => new { a.TenantId, a.RecipientTenantId });
    }
}
