// <copyright file="ContractSignatureEventConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ContractSignatureEvent"/> to the Laravel table "contract_signature_events".
/// </summary>
public sealed class ContractSignatureEventConfiguration : IEntityTypeConfiguration<ContractSignatureEvent>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ContractSignatureEvent> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("contract_signature_events");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.RequestId).IsRequired();
        _ = builder.Property(e => e.SignerId);
        _ = builder.Property(e => e.Event).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.ActorId);
        _ = builder.Property(e => e.Metadata);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ContractSignatureRequest>().WithMany().HasForeignKey(e => e.RequestId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.RequestId, e.CreatedAt });
    }
}
