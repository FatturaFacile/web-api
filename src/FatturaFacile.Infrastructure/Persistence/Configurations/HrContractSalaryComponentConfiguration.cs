// <copyright file="HrContractSalaryComponentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ContractSalaryComponent"/> to the hr_contract_salary_components table.</summary>
public sealed class HrContractSalaryComponentConfiguration : IEntityTypeConfiguration<ContractSalaryComponent>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ContractSalaryComponent> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("hr_contract_salary_components");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ContractId);
        _ = builder.Property(e => e.WageTypeCode).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Description).HasMaxLength(150).IsRequired();
        _ = builder.Property(e => e.Amount).HasPrecision(18, 2);
        _ = builder.Property(e => e.Frequency).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.ValidFrom);
        _ = builder.Property(e => e.ValidTo);
        _ = builder.HasIndex(e => new { e.TenantId, e.ContractId });
    }
}
