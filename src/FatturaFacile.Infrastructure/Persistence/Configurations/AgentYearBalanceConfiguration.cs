// <copyright file="AgentYearBalanceConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="AgentYearBalance"/> to the Laravel table "agc_agent_year_balances".
/// </summary>
public sealed class AgentYearBalanceConfiguration : IEntityTypeConfiguration<AgentYearBalance>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AgentYearBalance> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("agc_agent_year_balances");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.AgentProfileId);
        _ = builder.Property(e => e.Year);
        _ = builder.Property(e => e.CommissionYtd).HasPrecision(14, 2);
        _ = builder.Property(e => e.EnasarcoBaseYtd).HasPrecision(14, 2);
        _ = builder.Property(e => e.EnasarcoAgentYtd).HasPrecision(14, 2);
        _ = builder.Property(e => e.EnasarcoCompanyYtd).HasPrecision(14, 2);
        _ = builder.Property(e => e.FirrYtd).HasPrecision(14, 2);
        _ = builder.Property(e => e.Massimale).HasPrecision(14, 2);
        _ = builder.Property(e => e.Minimale).HasPrecision(14, 2);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.AgentProfileId, e.Year }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
