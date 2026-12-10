// <copyright file="ClmContractVersionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Clm;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ClmContractVersion"/> to the Laravel table "clm_contract_versions": the version number is unique in a
/// contract among the versions that were not deleted.
/// </summary>
public sealed class ClmContractVersionConfiguration : IEntityTypeConfiguration<ClmContractVersion>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ClmContractVersion> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("clm_contract_versions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(v => v.TenantId);
        _ = builder.Property(v => v.ContractId).IsRequired();
        _ = builder.Property(v => v.VersionNumber);
        _ = builder.Property(v => v.ChangeSummary).HasMaxLength(ClmContractVersion.SummaryMaxLength).IsRequired();
        _ = builder.Property(v => v.DiffPayload);
        _ = builder.Property(v => v.SnapshotPayload).IsRequired();
        _ = builder.Property(v => v.DocumentFileId);
        _ = builder.Property(v => v.ContentHash).HasMaxLength(64).IsRequired();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(v => v.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ClmContractAgreement>().WithMany().HasForeignKey(v => v.ContractId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(v => new { v.ContractId, v.VersionNumber }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
