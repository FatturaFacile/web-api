// <copyright file="ClmLinkedRecordConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Clm;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ClmLinkedRecord"/> to the Laravel table "clm_contract_linked_records": a record of a module is linked once
/// to a contract.
/// </summary>
public sealed class ClmLinkedRecordConfiguration : IEntityTypeConfiguration<ClmLinkedRecord>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ClmLinkedRecord> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("clm_contract_linked_records");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(l => l.TenantId);
        _ = builder.Property(l => l.ContractId).IsRequired();
        _ = builder.Property(l => l.ModuleCode).HasMaxLength(32).IsRequired();
        _ = builder.Property(l => l.LinkedEntityType).HasMaxLength(120).IsRequired();
        _ = builder.Property(l => l.LinkedEntityId);
        _ = builder.Property(l => l.ExternalReference).HasMaxLength(120);
        _ = builder.Property(l => l.CommittedAmount).HasPrecision(18, 4);
        _ = builder.Property(l => l.ConsumedAmount).HasPrecision(18, 4);
        _ = builder.Property(l => l.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(l => l.SyncIndexation);
        _ = builder.Property(l => l.LastSyncedAt);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(l => l.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ClmContractAgreement>().WithMany().HasForeignKey(l => l.ContractId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(l => new { l.TenantId, l.ContractId, l.ModuleCode, l.LinkedEntityId }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(l => l.LinkedEntityId);
    }
}
