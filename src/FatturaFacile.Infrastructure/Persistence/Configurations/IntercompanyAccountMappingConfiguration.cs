// <copyright file="IntercompanyAccountMappingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="IntercompanyAccountMapping"/> to the Laravel table "gl_intercompany_account_mappings": the mappings go with their
/// relation. The accounts belong to the two companies of the relation, so they have no foreign key to the chart of the active tenant.
/// </summary>
public sealed class IntercompanyAccountMappingConfiguration : IEntityTypeConfiguration<IntercompanyAccountMapping>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<IntercompanyAccountMapping> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("gl_intercompany_account_mappings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(m => m.TenantId);
        _ = builder.Property(m => m.RelationId).IsRequired();
        _ = builder.Property(m => m.MappingType).HasMaxLength(ConsolidationVocabulary.ValueMaxLength).IsRequired();
        _ = builder.Property(m => m.AccountAId).IsRequired();
        _ = builder.Property(m => m.AccountBId);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(m => m.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<IntercompanyRelation>().WithMany().HasForeignKey(m => m.RelationId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(m => m.TenantId);
        _ = builder.HasIndex(m => m.RelationId);
    }
}
