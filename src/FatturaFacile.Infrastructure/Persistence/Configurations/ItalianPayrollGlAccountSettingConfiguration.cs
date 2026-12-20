// <copyright file="ItalianPayrollGlAccountSettingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ItalianPayroll;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ItalianPayrollGlAccountSetting"/> to the ipp_gl_account_settings table.</summary>
public sealed class ItalianPayrollGlAccountSettingConfiguration : IEntityTypeConfiguration<ItalianPayrollGlAccountSetting>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ItalianPayrollGlAccountSetting> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("ipp_gl_account_settings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Role).HasMaxLength(30);
        _ = builder.Property(e => e.AccountId);
        _ = builder.HasIndex(e => new { e.TenantId, e.Role });
    }
}
