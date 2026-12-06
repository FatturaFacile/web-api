// <copyright file="SalesTeamConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SalesTeam"/> to "sales_teams". The tenant cascades on delete.
/// </summary>
public sealed class SalesTeamConfiguration : IEntityTypeConfiguration<SalesTeam>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SalesTeam> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sales_teams");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(t => t.TenantId);
        _ = builder.Property(t => t.Name).HasMaxLength(SalesTeam.NameMaxLength).IsRequired();

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(t => t.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
