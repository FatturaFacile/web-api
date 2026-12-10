// <copyright file="ContractClauseFallbackConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ContractClauseFallback"/> to the Laravel table "contract_clause_fallbacks".
/// </summary>
public sealed class ContractClauseFallbackConfiguration : IEntityTypeConfiguration<ContractClauseFallback>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ContractClauseFallback> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("contract_clause_fallbacks");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(f => f.TenantId);
        _ = builder.Property(f => f.ClauseId).IsRequired();
        _ = builder.Property(f => f.Rank);
        _ = builder.Property(f => f.Title).HasMaxLength(ContractClauseFallback.TitleMaxLength).IsRequired();
        _ = builder.Property(f => f.Body).IsRequired();
        _ = builder.Property(f => f.RequiresApproval);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(f => f.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ContractClause>().WithMany().HasForeignKey(f => f.ClauseId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(f => new { f.ClauseId, f.Rank });
    }
}
