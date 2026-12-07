// <copyright file="EnasarcoParameterConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="EnasarcoParameter"/> to the Laravel table "enasarco_parameters": one row per tenant, year and agent type.
/// </summary>
public sealed class EnasarcoParameterConfiguration : IEntityTypeConfiguration<EnasarcoParameter>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<EnasarcoParameter> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("enasarco_parameters");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(p => p.TenantId);
        _ = builder.Property(p => p.Year);
        _ = builder.Property(p => p.AgentType).HasMaxLength(EnasarcoParameter.AgentTypeMaxLength).IsRequired();
        _ = builder.Property(p => p.RatePercent).HasPrecision(7, 2);
        _ = builder.Property(p => p.AgentSharePercent).HasPrecision(7, 2);
        _ = builder.Property(p => p.AnnualCeiling).HasPrecision(18, 2);
        _ = builder.Property(p => p.MinimumContribution).HasPrecision(18, 2);
        _ = builder.Property(p => p.Source).HasMaxLength(EnasarcoParameter.SourceMaxLength).IsRequired();

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(p => p.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(p => new { p.TenantId, p.Year, p.AgentType }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
