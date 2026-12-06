// <copyright file="SbcPublicPrivateTenderConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales.BoundedContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SbcPublicPrivateTender"/> to "sbc_public_private_tenders". The tenant cascades on delete.
/// </summary>
public sealed class SbcPublicPrivateTenderConfiguration : IEntityTypeConfiguration<SbcPublicPrivateTender>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SbcPublicPrivateTender> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sbc_public_private_tenders");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId).HasColumnName("tenant_id");
        _ = builder.Property(e => e.DossierId).HasColumnName("dossier_id");
        _ = builder.Property(e => e.ConvertedOrderId).HasColumnName("converted_order_id");
        _ = builder.Property(e => e.TenderCode).HasColumnName("tender_code").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Title).HasColumnName("title").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.ProcurementFramework).HasColumnName("procurement_framework").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.ContractingAuthority).HasColumnName("contracting_authority").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.CigCode).HasColumnName("cig_code").HasMaxLength(255);
        _ = builder.Property(e => e.CupCode).HasColumnName("cup_code").HasMaxLength(255);
        _ = builder.Property(e => e.SoaCategory).HasColumnName("soa_category").HasMaxLength(255);
        _ = builder.Property(e => e.EdgueStatus).HasColumnName("edgue_status").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.FvoePassoeRef).HasColumnName("fvoe_passoe_ref").HasMaxLength(255);
        _ = builder.Property(e => e.QualificationVault).HasColumnName("qualification_vault");
        _ = builder.Property(e => e.AdminEnvelopeStatus).HasColumnName("admin_envelope_status").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.TechnicalEnvelopeScore).HasColumnName("technical_envelope_score").HasPrecision(18, 2);
        _ = builder.Property(e => e.EconomicEnvelopeScore).HasColumnName("economic_envelope_score").HasPrecision(18, 2);
        _ = builder.Property(e => e.TotalAwardScore).HasColumnName("total_award_score").HasPrecision(18, 2);
        _ = builder.Property(e => e.BidAmount).HasColumnName("bid_amount").HasPrecision(18, 2);
        _ = builder.Property(e => e.Currency).HasColumnName("currency").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.PipelineStage).HasColumnName("pipeline_stage").HasMaxLength(255).IsRequired();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.TenantId);
    }
}
