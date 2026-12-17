// <copyright file="HrResidencePermitConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ResidencePermit"/> to the hr_employee_residence_permits table.</summary>
public sealed class HrResidencePermitConfiguration : IEntityTypeConfiguration<ResidencePermit>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ResidencePermit> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("hr_employee_residence_permits");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.EmployeeId);
        _ = builder.Property(e => e.PermitType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.PermitNumber);
        _ = builder.Property(e => e.IssuedOn);
        _ = builder.Property(e => e.ExpiresOn);
        _ = builder.Property(e => e.RenewalRequested);
        _ = builder.Property(e => e.RenewalRequestedOn);
        _ = builder.Property(e => e.Notes).HasMaxLength(1000);
        _ = builder.HasIndex(e => new { e.TenantId, e.EmployeeId });
    }
}
