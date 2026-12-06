// <copyright file="BlanketAgreementConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="BlanketAgreement"/> to "blanket_agreements". The tenant and the contact cascade on delete, as in Laravel.
/// </summary>
public sealed class BlanketAgreementConfiguration : IEntityTypeConfiguration<BlanketAgreement>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<BlanketAgreement> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("blanket_agreements");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(a => a.TenantId);
        _ = builder.Property(a => a.AgreementNumber).HasMaxLength(BlanketAgreement.NumberMaxLength).IsRequired();
        _ = builder.Property(a => a.ContactId).IsRequired();
        _ = builder.Property(a => a.CurrencyCode).HasMaxLength(3).IsRequired();
        _ = builder.Property(a => a.ExchangeRate).HasPrecision(18, 6);
        _ = builder.Property(a => a.AgreementType).HasMaxLength(30).IsRequired();
        _ = builder.Property(a => a.ValidFrom);
        _ = builder.Property(a => a.ValidTo);
        _ = builder.Property(a => a.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(a => a.TotalCommittedAmount).HasPrecision(18, 4);
        _ = builder.Property(a => a.TotalCalledOffAmount).HasPrecision(18, 4);
        _ = builder.Property(a => a.PricingLockMode).HasMaxLength(40).IsRequired();
        _ = builder.Property(a => a.OverReleaseTolerancePercent).HasPrecision(5, 2);
        _ = builder.Property(a => a.PaymentTerms).HasMaxLength(BlanketAgreement.PaymentTermsMaxLength);
        _ = builder.Property(a => a.Incoterms).HasMaxLength(BlanketAgreement.IncotermsMaxLength);
        _ = builder.Property(a => a.Notes);
        _ = builder.Property(a => a.RenewedFromId);
        _ = builder.Property(a => a.ActivatedAt);
        _ = builder.Property(a => a.ClosedAt);
        _ = builder.Ignore(a => a.RemainingAmount);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(a => a.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(a => a.ContactId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(a => new { a.TenantId, a.AgreementNumber });
        _ = builder.HasIndex(a => new { a.TenantId, a.Status });
        _ = builder.HasIndex(a => a.ContactId);
    }
}
