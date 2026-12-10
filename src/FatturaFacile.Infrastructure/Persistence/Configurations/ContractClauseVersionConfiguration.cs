// <copyright file="ContractClauseVersionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ContractClauseVersion"/> to the Laravel table "contract_clause_versions".
/// </summary>
public sealed class ContractClauseVersionConfiguration : IEntityTypeConfiguration<ContractClauseVersion>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ContractClauseVersion> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("contract_clause_versions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(v => v.TenantId);
        _ = builder.Property(v => v.ClauseId).IsRequired();
        _ = builder.Property(v => v.VersionNo);
        _ = builder.Property(v => v.Body).IsRequired();
        _ = builder.Property(v => v.ChangeNote).HasMaxLength(ContractClauseVersion.ChangeNoteMaxLength);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(v => v.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ContractClause>().WithMany().HasForeignKey(v => v.ClauseId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(v => new { v.ClauseId, v.VersionNo }).IsUnique();
    }
}
