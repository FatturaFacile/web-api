// <copyright file="ConsolidationMemberConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ConsolidationMember"/> to the Laravel table "gl_consolidation_members": the members go with their group, and the
/// member tenant is any tenant the signed-in user can access.
/// </summary>
public sealed class ConsolidationMemberConfiguration : IEntityTypeConfiguration<ConsolidationMember>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ConsolidationMember> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("gl_consolidation_members");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(m => m.TenantId);
        _ = builder.Property(m => m.GroupId).IsRequired();
        _ = builder.Property(m => m.MemberTenantId).IsRequired();
        _ = builder.Property(m => m.OwnershipPercentage).HasPrecision(18, ConsolidationMember.PercentageDecimals);
        _ = builder.Property(m => m.ConsolidationMethod).HasMaxLength(ConsolidationVocabulary.ValueMaxLength).IsRequired();
        _ = builder.Property(m => m.IsParent);
        _ = builder.Property(m => m.HolderTenantId);
        _ = builder.Property(m => m.FiscalYearOffsetMonths);
        _ = builder.Property(m => m.TaxRate).HasPrecision(18, ConsolidationMember.PercentageDecimals);
        _ = builder.Property(m => m.ConsolidationBasis).HasMaxLength(ConsolidationVocabulary.ValueMaxLength).IsRequired();

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(m => m.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ConsolidationGroup>().WithMany().HasForeignKey(m => m.GroupId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(m => m.TenantId);
        _ = builder.HasIndex(m => new { m.GroupId, m.MemberTenantId });
    }
}
