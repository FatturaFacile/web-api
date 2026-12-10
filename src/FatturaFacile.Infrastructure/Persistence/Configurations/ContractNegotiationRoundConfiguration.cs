// <copyright file="ContractNegotiationRoundConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ContractNegotiationRound"/> to the Laravel table "contract_negotiation_rounds". The contract is a customer
/// or a supplier contract, so it has no foreign key.
/// </summary>
public sealed class ContractNegotiationRoundConfiguration : IEntityTypeConfiguration<ContractNegotiationRound>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ContractNegotiationRound> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("contract_negotiation_rounds");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(r => r.TenantId);
        _ = builder.Property(r => r.ContractKind).HasMaxLength(16).IsRequired();
        _ = builder.Property(r => r.ContractId).IsRequired();
        _ = builder.Property(r => r.RoundNo);
        _ = builder.Property(r => r.Status).HasMaxLength(16).IsRequired();
        _ = builder.Property(r => r.Outcome).HasMaxLength(16);
        _ = builder.Property(r => r.Summary);
        _ = builder.Property(r => r.OpenedBy);
        _ = builder.Property(r => r.ClosedAt);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(r => r.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(r => new { r.ContractKind, r.ContractId, r.RoundNo }).IsUnique();
    }
}
