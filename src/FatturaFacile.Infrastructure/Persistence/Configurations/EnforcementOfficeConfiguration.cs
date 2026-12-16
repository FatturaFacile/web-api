// <copyright file="EnforcementOfficeConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DebtCollection;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="EnforcementOffice"/> to the Laravel table "dc_enforcement_offices".</summary>
public sealed class EnforcementOfficeConfiguration : IEntityTypeConfiguration<EnforcementOffice>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<EnforcementOffice> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("dc_enforcement_offices");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Name).HasMaxLength(200).IsRequired();
        _ = builder.Property(e => e.PostalCodeFrom).HasMaxLength(10);
        _ = builder.Property(e => e.PostalCodeTo).HasMaxLength(10);
        _ = builder.Property(e => e.Address).HasMaxLength(255);
        _ = builder.Property(e => e.PostalCode).HasMaxLength(10);
        _ = builder.Property(e => e.City).HasMaxLength(120);
        _ = builder.Property(e => e.Canton).HasMaxLength(2);
        _ = builder.Property(e => e.Email).HasMaxLength(255);
        _ = builder.HasIndex(e => new { e.TenantId, e.PostalCodeFrom });
    }
}
