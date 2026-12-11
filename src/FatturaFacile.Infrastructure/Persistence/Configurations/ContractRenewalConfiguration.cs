// <copyright file="ContractRenewalConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ContractRegister;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ContractRenewal"/> to the Laravel table "contract_renewals".
/// </summary>
public sealed class ContractRenewalConfiguration : IEntityTypeConfiguration<ContractRenewal>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ContractRenewal> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("contract_renewals");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(r => r.TenantId);
        _ = builder.Property(r => r.ContractKind).HasMaxLength(ContractAlert.ContractKindMaxLength).IsRequired();
        _ = builder.Property(r => r.ContractId).IsRequired();
        _ = builder.Property(r => r.PreviousEndDate);
        _ = builder.Property(r => r.NewEndDate);
        _ = builder.Property(r => r.Mode).HasMaxLength(ContractRenewal.ModeMaxLength).IsRequired();
        _ = builder.Property(r => r.RenewedBy);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(r => r.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(r => new { r.TenantId, r.ContractKind, r.ContractId });
    }
}
