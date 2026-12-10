// <copyright file="ClmContractObligationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Clm;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ClmContractObligation"/> to the Laravel table "clm_contract_obligations".
/// </summary>
public sealed class ClmContractObligationConfiguration : IEntityTypeConfiguration<ClmContractObligation>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ClmContractObligation> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("clm_contract_obligations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(o => o.TenantId);
        _ = builder.Property(o => o.ContractId).IsRequired();
        _ = builder.Property(o => o.Title).HasMaxLength(ClmContractObligation.TitleMaxLength).IsRequired();
        _ = builder.Property(o => o.Description);
        _ = builder.Property(o => o.ObligationType).HasMaxLength(40).IsRequired();
        _ = builder.Property(o => o.OwnerUserId);
        _ = builder.Property(o => o.DueDate);
        _ = builder.Property(o => o.RecurrenceRule).HasMaxLength(255);
        _ = builder.Property(o => o.Status).HasMaxLength(24).IsRequired();
        _ = builder.Property(o => o.CompletedAt);
        _ = builder.Property(o => o.CompletedByUserId);
        _ = builder.Property(o => o.EvidenceDocumentId);
        _ = builder.Property(o => o.OverdueNotifiedAt);
        _ = builder.Property(o => o.CompletionNotes);
        _ = builder.Property(o => o.ParentObligationId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(o => o.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ClmContractAgreement>().WithMany().HasForeignKey(o => o.ContractId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(o => new { o.TenantId, o.Status, o.DueDate });
        _ = builder.HasIndex(o => new { o.TenantId, o.OwnerUserId });
    }
}
