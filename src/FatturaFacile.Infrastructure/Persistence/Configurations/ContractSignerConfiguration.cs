// <copyright file="ContractSignerConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ContractSigner"/> to the Laravel table "contract_signers".
/// </summary>
public sealed class ContractSignerConfiguration : IEntityTypeConfiguration<ContractSigner>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ContractSigner> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("contract_signers");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(s => s.TenantId);
        _ = builder.Property(s => s.RequestId).IsRequired();
        _ = builder.Property(s => s.Name).HasMaxLength(255).IsRequired();
        _ = builder.Property(s => s.Email).HasMaxLength(255).IsRequired();
        _ = builder.Property(s => s.Position);
        _ = builder.Property(s => s.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(s => s.TokenHash).HasMaxLength(64);
        _ = builder.Property(s => s.SignedAt);
        _ = builder.Property(s => s.SignatureHash).HasMaxLength(64);
        _ = builder.Property(s => s.DeclineReason).HasMaxLength(500);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(s => s.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ContractSignatureRequest>().WithMany().HasForeignKey(s => s.RequestId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(s => new { s.RequestId, s.Position });
    }
}
