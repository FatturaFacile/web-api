// <copyright file="ContractTemplateClauseConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ContractTemplateClause"/> to the Laravel table "contract_template_clauses".
/// </summary>
public sealed class ContractTemplateClauseConfiguration : IEntityTypeConfiguration<ContractTemplateClause>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ContractTemplateClause> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("contract_template_clauses");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(c => c.TenantId);
        _ = builder.Property(c => c.TemplateId).IsRequired();
        _ = builder.Property(c => c.ClauseId).IsRequired();
        _ = builder.Property(c => c.Position);
        _ = builder.Property(c => c.IsOptional);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(c => c.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ContractTemplate>().WithMany().HasForeignKey(c => c.TemplateId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ContractClause>().WithMany().HasForeignKey(c => c.ClauseId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(c => new { c.TemplateId, c.Position });
    }
}
