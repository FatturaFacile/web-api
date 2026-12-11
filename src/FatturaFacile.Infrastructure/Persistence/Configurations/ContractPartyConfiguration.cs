// <copyright file="ContractPartyConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ContractRegister;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ContractParty"/> to the Laravel table "contract_parties".
/// </summary>
public sealed class ContractPartyConfiguration : IEntityTypeConfiguration<ContractParty>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ContractParty> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("contract_parties");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(p => p.TenantId);
        _ = builder.Property(p => p.ContractKind).HasMaxLength(ContractAlert.ContractKindMaxLength).IsRequired();
        _ = builder.Property(p => p.ContractId).IsRequired();
        _ = builder.Property(p => p.PartyType).HasMaxLength(20).IsRequired();
        _ = builder.Property(p => p.PartyId);
        _ = builder.Property(p => p.Name).HasMaxLength(ContractParty.TextMaxLength);
        _ = builder.Property(p => p.Role).HasMaxLength(40).IsRequired();
        _ = builder.Property(p => p.Email).HasMaxLength(ContractParty.TextMaxLength);
        _ = builder.Property(p => p.Notes).HasMaxLength(ContractParty.NotesMaxLength);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(p => p.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(p => new { p.TenantId, p.ContractKind, p.ContractId });
    }
}
