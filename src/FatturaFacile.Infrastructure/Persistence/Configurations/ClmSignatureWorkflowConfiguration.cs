// <copyright file="ClmSignatureWorkflowConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Clm;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ClmSignatureWorkflow"/> to the Laravel table "clm_contract_signatures".
/// </summary>
public sealed class ClmSignatureWorkflowConfiguration : IEntityTypeConfiguration<ClmSignatureWorkflow>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ClmSignatureWorkflow> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("clm_contract_signatures");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(w => w.TenantId);
        _ = builder.Property(w => w.ContractId).IsRequired();
        _ = builder.Property(w => w.ContractVersionId);
        _ = builder.Property(w => w.EnvelopeId);
        _ = builder.Property(w => w.GoverningLaw).HasMaxLength(24).IsRequired();
        _ = builder.Property(w => w.Jurisdiction).HasMaxLength(20).IsRequired();
        _ = builder.Property(w => w.RequiresDoubleSignatureArt1341);
        _ = builder.Property(w => w.OnerousClauseIds);
        _ = builder.Property(w => w.OnerousClauseSummary);
        _ = builder.Property(w => w.Status).HasMaxLength(32).IsRequired();
        _ = builder.Property(w => w.SignerName).HasMaxLength(ClmContractAgreement.TitleMaxLength).IsRequired();
        _ = builder.Property(w => w.SignerEmail).HasMaxLength(ClmContractAgreement.TitleMaxLength).IsRequired();
        _ = builder.Property(w => w.PrimarySignatureSignedAt);
        _ = builder.Property(w => w.PrimarySignatureHash).HasMaxLength(64);
        _ = builder.Property(w => w.DoubleSignatureSignedAt);
        _ = builder.Property(w => w.DoubleSignatureHash).HasMaxLength(64);
        _ = builder.Property(w => w.DoubleSignatureAcknowledgmentText);
        _ = builder.Property(w => w.SentAt);
        _ = builder.Property(w => w.CompletedAt);
        _ = builder.Ignore(w => w.IsOpen);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(w => w.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ClmContractAgreement>().WithMany().HasForeignKey(w => w.ContractId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(w => new { w.ContractId, w.Status });
        _ = builder.HasIndex(w => w.EnvelopeId);
    }
}
