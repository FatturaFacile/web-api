// <copyright file="IntercompanyRelationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="IntercompanyRelation"/> to the Laravel table "gl_intercompany_relations": the relations go with their group.
/// </summary>
public sealed class IntercompanyRelationConfiguration : IEntityTypeConfiguration<IntercompanyRelation>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<IntercompanyRelation> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("gl_intercompany_relations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(r => r.TenantId);
        _ = builder.Property(r => r.GroupId).IsRequired();
        _ = builder.Property(r => r.EntityATenantId).IsRequired();
        _ = builder.Property(r => r.EntityBTenantId).IsRequired();
        _ = builder.Property(r => r.ToleranceAmount).HasPrecision(18, IntercompanyRelation.ToleranceDecimals);
        _ = builder.Property(r => r.Currency).HasMaxLength(ConsolidationGroup.CurrencyLength);
        _ = builder.Property(r => r.Description).HasMaxLength(IntercompanyRelation.DescriptionMaxLength);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(r => r.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ConsolidationGroup>().WithMany().HasForeignKey(r => r.GroupId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(r => r.TenantId);
        _ = builder.HasIndex(r => r.GroupId);
    }
}
