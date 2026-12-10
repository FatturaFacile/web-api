// <copyright file="ContractClauseConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ContractClause"/> to the Laravel table "contract_clauses".
/// </summary>
public sealed class ContractClauseConfiguration : IEntityTypeConfiguration<ContractClause>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ContractClause> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("contract_clauses");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(c => c.TenantId);
        _ = builder.Property(c => c.Code).HasMaxLength(ContractClause.CodeMaxLength).IsRequired();
        _ = builder.Property(c => c.Title).HasMaxLength(ContractClause.TitleMaxLength).IsRequired();
        _ = builder.Property(c => c.Category).HasMaxLength(ContractClause.CategoryMaxLength);
        _ = builder.Property(c => c.Status).HasMaxLength(16).IsRequired();
        _ = builder.Property(c => c.CurrentVersionNo);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(c => c.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(c => new { c.TenantId, c.Code });
        _ = builder.HasIndex(c => new { c.TenantId, c.Status });
    }
}
