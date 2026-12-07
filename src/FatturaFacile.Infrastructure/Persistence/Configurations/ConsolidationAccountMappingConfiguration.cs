// <copyright file="ConsolidationAccountMappingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ConsolidationAccountMapping"/> to the Laravel table "gl_consolidation_account_mappings": the mappings go with their
/// group. The account belongs to the member company, so it has no foreign key to the chart of the active tenant.
/// </summary>
public sealed class ConsolidationAccountMappingConfiguration : IEntityTypeConfiguration<ConsolidationAccountMapping>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ConsolidationAccountMapping> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("gl_consolidation_account_mappings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(m => m.TenantId);
        _ = builder.Property(m => m.GroupId).IsRequired();
        _ = builder.Property(m => m.MemberTenantId).IsRequired();
        _ = builder.Property(m => m.AccountId).IsRequired();
        _ = builder.Property(m => m.GroupAccountCode).HasMaxLength(ConsolidationGroup.CodeMaxLength).IsRequired();
        _ = builder.Property(m => m.GroupAccountName).HasMaxLength(ConsolidationAccountMapping.NameMaxLength);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(m => m.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ConsolidationGroup>().WithMany().HasForeignKey(m => m.GroupId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(m => m.TenantId);
        _ = builder.HasIndex(m => new { m.GroupId, m.MemberTenantId, m.AccountId });
    }
}
