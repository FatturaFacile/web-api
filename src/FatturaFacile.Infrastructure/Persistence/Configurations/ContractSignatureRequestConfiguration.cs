// <copyright file="ContractSignatureRequestConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ContractSignatureRequest"/> to the Laravel table "contract_signature_requests". The contract is a customer
/// or a supplier contract, so it has no foreign key.
/// </summary>
public sealed class ContractSignatureRequestConfiguration : IEntityTypeConfiguration<ContractSignatureRequest>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ContractSignatureRequest> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("contract_signature_requests");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(r => r.TenantId);
        _ = builder.Property(r => r.ContractKind).HasMaxLength(20).IsRequired();
        _ = builder.Property(r => r.ContractId).IsRequired();
        _ = builder.Property(r => r.DocumentVersionId).IsRequired();
        _ = builder.Property(r => r.Provider).HasMaxLength(ContractSignatureRequest.ProviderMaxLength).IsRequired();
        _ = builder.Property(r => r.ProviderReference).HasMaxLength(120);
        _ = builder.Property(r => r.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(r => r.OrderMode).HasMaxLength(20).IsRequired();
        _ = builder.Property(r => r.DocumentHash).HasMaxLength(64).IsRequired();
        _ = builder.Property(r => r.ExpiresOn);
        _ = builder.Property(r => r.SentAt);
        _ = builder.Property(r => r.CompletedAt);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(r => r.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ContractDocumentVersion>().WithMany().HasForeignKey(r => r.DocumentVersionId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(r => new { r.ContractKind, r.ContractId });
    }
}
