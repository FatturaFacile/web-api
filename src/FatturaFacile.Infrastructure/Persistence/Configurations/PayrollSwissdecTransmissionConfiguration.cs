// <copyright file="PayrollSwissdecTransmissionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PayrollManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PayrollSwissdecTransmission"/>.</summary>
public sealed class PayrollSwissdecTransmissionConfiguration : IEntityTypeConfiguration<PayrollSwissdecTransmission>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PayrollSwissdecTransmission> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("payroll_swissdec_transmissions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Year);
        _ = builder.Property(e => e.Version).HasMaxLength(10);
        _ = builder.Property(e => e.DeclarationId).HasMaxLength(60);
        _ = builder.Property(e => e.Status).HasMaxLength(20);
        _ = builder.Property(e => e.ReceivedAt);
        _ = builder.Property(e => e.EmployeeCount);
        _ = builder.Property(e => e.TotalGrossSalary).HasPrecision(18, 2);
        _ = builder.HasIndex(e => new { e.TenantId, e.Year });
    }
}
