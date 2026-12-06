// <copyright file="ProfitCenterConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ProfitCenter"/> to "profit_centers". The code is not unique in the database (as in Laravel): the uniqueness among the live rows
/// of the tenant is checked by the request validation.
/// </summary>
public sealed class ProfitCenterConfiguration : IEntityTypeConfiguration<ProfitCenter>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ProfitCenter> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("profit_centers");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(c => c.TenantId);
        _ = builder.Property(c => c.CompanyId);
        _ = builder.Property(c => c.Code).HasMaxLength(DimensionRules.CodeMaxLength).IsRequired();
        _ = builder.Property(c => c.Name).HasMaxLength(DimensionRules.NameMaxLength).IsRequired();
        _ = builder.Property(c => c.IsActive);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(c => c.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(c => new { c.TenantId, c.Code });
        _ = builder.HasIndex(c => c.CompanyId);
    }
}
