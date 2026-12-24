// <copyright file="ViDaDrrSubmissionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.MultiCountryTaxEngine;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ViDaDrrSubmission"/> to the vida_drr_submissions table.</summary>
public sealed class ViDaDrrSubmissionConfiguration : IEntityTypeConfiguration<ViDaDrrSubmission>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ViDaDrrSubmission> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("vida_drr_submissions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.Property(e => e.InvoiceId);
        _ = builder.Property(e => e.InvoiceNumber).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.SupplyDate);
        _ = builder.Property(e => e.SellerCountry).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.BuyerCountry).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.BuyerVatNumber).HasMaxLength(40);
        _ = builder.Property(e => e.Regime).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.TaxableAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.TaxAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.CurrencyCode).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.Uncl5305CategoryCode).HasMaxLength(5).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.DrrPayload).IsRequired();
        _ = builder.Property(e => e.En16931XmlHash).HasMaxLength(64);
        _ = builder.Property(e => e.SubmittedAt);
        _ = builder.Property(e => e.AcknowledgedAt);
        _ = builder.Property(e => e.ErrorMessage);
        _ = builder.HasIndex(e => new { e.TenantId, e.SupplyDate });
    }
}
