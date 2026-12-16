// <copyright file="CreditInsuranceCoverConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CreditManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CreditInsuranceCover"/> to the Laravel table "credit_insurance_covers".</summary>
public sealed class CreditInsuranceCoverConfiguration : IEntityTypeConfiguration<CreditInsuranceCover>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CreditInsuranceCover> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("credit_insurance_covers");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PolicyId);
        _ = builder.Property(e => e.CustomerId);
        _ = builder.Property(e => e.InsuredLimit).HasPrecision(15, 2);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.GrantedOn);
        _ = builder.Property(e => e.ExpiresOn);
        _ = builder.Property(e => e.Notes).HasMaxLength(2000);
        _ = builder.HasIndex(e => new { e.TenantId, e.PolicyId, e.CustomerId });
        _ = builder.HasIndex(e => new { e.TenantId, e.CustomerId, e.Status });
    }
}
