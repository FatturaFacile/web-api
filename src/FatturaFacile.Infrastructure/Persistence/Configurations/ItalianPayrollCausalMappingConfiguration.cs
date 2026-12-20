// <copyright file="ItalianPayrollCausalMappingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ItalianPayroll;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ItalianPayrollCausalMapping"/> to the ipp_causal_mappings table.</summary>
public sealed class ItalianPayrollCausalMappingConfiguration : IEntityTypeConfiguration<ItalianPayrollCausalMapping>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ItalianPayrollCausalMapping> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("ipp_causal_mappings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ConsultantFormat).HasMaxLength(30);
        _ = builder.Property(e => e.CausalCode).HasMaxLength(10);
        _ = builder.Property(e => e.ExternalCode).HasMaxLength(24);
        _ = builder.HasIndex(e => new { e.TenantId, e.ConsultantFormat, e.CausalCode });
    }
}
