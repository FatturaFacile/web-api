// <copyright file="PayrollLegalParameterConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PayrollManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PayrollLegalParameter"/> to "payroll_legal_parameters".</summary>
public sealed class PayrollLegalParameterConfiguration : IEntityTypeConfiguration<PayrollLegalParameter>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PayrollLegalParameter> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("payroll_legal_parameters");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Topic).HasMaxLength(60);
        _ = builder.Property(e => e.Year);
        _ = builder.Property(e => e.Parameters);
        _ = builder.Property(e => e.Source).HasMaxLength(2000);
        _ = builder.HasIndex(e => new { e.TenantId, e.Topic, e.Year }).IsUnique();
    }
}
