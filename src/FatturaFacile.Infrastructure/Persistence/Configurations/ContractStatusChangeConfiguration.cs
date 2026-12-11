// <copyright file="ContractStatusChangeConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ContractRegister;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ContractStatusChange"/> to the Laravel table "contract_status_changes".
/// </summary>
public sealed class ContractStatusChangeConfiguration : IEntityTypeConfiguration<ContractStatusChange>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ContractStatusChange> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("contract_status_changes");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(c => c.TenantId);
        _ = builder.Property(c => c.ContractKind).HasMaxLength(ContractAlert.ContractKindMaxLength).IsRequired();
        _ = builder.Property(c => c.ContractId).IsRequired();
        _ = builder.Property(c => c.FromStatus).HasMaxLength(ContractStatusChange.StatusMaxLength);
        _ = builder.Property(c => c.ToStatus).HasMaxLength(ContractStatusChange.StatusMaxLength).IsRequired();
        _ = builder.Property(c => c.Reason).HasMaxLength(ContractStatusChange.ReasonMaxLength);
        _ = builder.Property(c => c.ChangedBy);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(c => c.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(c => new { c.TenantId, c.ContractKind, c.ContractId, c.CreatedAt });
    }
}
