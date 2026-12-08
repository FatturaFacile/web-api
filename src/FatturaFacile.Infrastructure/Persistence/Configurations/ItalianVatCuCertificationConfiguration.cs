// <copyright file="ItalianVatCuCertificationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ItalianVatCuCertification"/> to the Laravel table "it_cu_certifications".
/// </summary>
public sealed class ItalianVatCuCertificationConfiguration : IEntityTypeConfiguration<ItalianVatCuCertification>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ItalianVatCuCertification> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("it_cu_certifications");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Year);
        _ = builder.Property(e => e.SupplierId);
        _ = builder.Property(e => e.ReasonCode).HasMaxLength(ItalianVatCuCertification.ReasonMaxLength).IsRequired();
        _ = builder.Property(e => e.RecipientName).HasMaxLength(ItalianVatCuCertification.NameMaxLength).IsRequired();
        _ = builder.Property(e => e.RecipientTaxCode).HasMaxLength(ItalianVatCuCertification.IdentifierMaxLength);
        _ = builder.Property(e => e.RecipientVatNumber).HasMaxLength(ItalianVatCuCertification.IdentifierMaxLength);
        _ = builder.Property(e => e.RecipientKind).HasMaxLength(ItalianVatCuCertification.KindMaxLength).IsRequired();
        _ = builder.Property(e => e.GrossAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.NonTaxableAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.TaxableAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.WithheldAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.ContributionsAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.PaymentsCount);
        _ = builder.Property(e => e.Status).HasMaxLength(ItalianVatCuCertification.StatusMaxLength).IsRequired();
        _ = builder.Property(e => e.ValidationErrorsJson).HasColumnName("validation_errors");
        _ = builder.Property(e => e.IssuedAt);
        _ = builder.Ignore(e => e.IsIssued);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Year, e.SupplierId, e.ReasonCode }).IsUnique();
    }
}
