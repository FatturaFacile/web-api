// <copyright file="CustomsAssessmentDecisionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CustomsAssessmentDecision"/> to the customs_assessment_decisions table.</summary>
public sealed class CustomsAssessmentDecisionConfiguration : IEntityTypeConfiguration<CustomsAssessmentDecision>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CustomsAssessmentDecision> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("customs_assessment_decisions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.DeclarationId);
        _ = builder.Property(e => e.Mrn).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Version);
        _ = builder.Property(e => e.DocumentType).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Direction).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.DocumentDate);
        _ = builder.Property(e => e.TraderDeclarationNumber).HasMaxLength(22);
        _ = builder.Property(e => e.DutyAmount).HasPrecision(16, 4);
        _ = builder.Property(e => e.VatAmount).HasPrecision(16, 4);
        _ = builder.Property(e => e.VatBaseAmount).HasPrecision(16, 4);
        _ = builder.Property(e => e.VatRate).HasPrecision(7, 2);
        _ = builder.Property(e => e.AmountNotCharged);
        _ = builder.Property(e => e.XmlPath).HasMaxLength(500).IsRequired();
        _ = builder.Property(e => e.XmlSha256).HasMaxLength(64).IsRequired();
        _ = builder.Property(e => e.PdfPath).HasMaxLength(500);
        _ = builder.Property(e => e.PdfSha256).HasMaxLength(64);
        _ = builder.Property(e => e.EnvelopePath).HasMaxLength(500);
        _ = builder.Property(e => e.EnvelopeSha256).HasMaxLength(64);
        _ = builder.Property(e => e.SignatureStatus).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.SignatureReport);
        _ = builder.Property(e => e.Gateway).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.RetrievedAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.Mrn, e.Version, e.DocumentType }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.DocumentDate });
        _ = builder.HasIndex(e => new { e.TenantId, e.DeclarationId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
