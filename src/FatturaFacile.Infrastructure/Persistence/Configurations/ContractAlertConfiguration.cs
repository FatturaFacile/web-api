// <copyright file="ContractAlertConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ContractRegister;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ContractAlert"/> to the Laravel table "contract_alerts".
/// </summary>
public sealed class ContractAlertConfiguration : IEntityTypeConfiguration<ContractAlert>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ContractAlert> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("contract_alerts");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(a => a.TenantId);
        _ = builder.Property(a => a.ContractKind).HasMaxLength(ContractAlert.ContractKindMaxLength).IsRequired();
        _ = builder.Property(a => a.ContractId).IsRequired();
        _ = builder.Property(a => a.AlertType).HasMaxLength(ContractAlert.TypeMaxLength).IsRequired();
        _ = builder.Property(a => a.DueOn);
        _ = builder.Property(a => a.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(a => a.AcknowledgedBy);
        _ = builder.Property(a => a.AcknowledgedAt);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(a => a.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(a => new { a.TenantId, a.Status, a.DueOn });
    }
}
