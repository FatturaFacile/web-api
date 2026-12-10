// <copyright file="ClmContractAgreementConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Clm;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ClmContractAgreement"/> to the Laravel table "clm_contract_agreements": the number is unique in a company
/// among the contracts that were not deleted.
/// </summary>
public sealed class ClmContractAgreementConfiguration : IEntityTypeConfiguration<ClmContractAgreement>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ClmContractAgreement> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("clm_contract_agreements");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(c => c.TenantId);
        _ = builder.Property(c => c.LegalEntityId);
        _ = builder.Property(c => c.ContractNumber).HasMaxLength(ClmContractAgreement.NumberMaxLength).IsRequired();
        _ = builder.Property(c => c.Title).HasMaxLength(ClmContractAgreement.TitleMaxLength).IsRequired();
        _ = builder.Property(c => c.Description);
        _ = builder.Property(c => c.CounterpartyType).HasMaxLength(32).IsRequired();
        _ = builder.Property(c => c.CounterpartyId);
        _ = builder.Property(c => c.CounterpartyName).HasMaxLength(ClmContractAgreement.TitleMaxLength);
        _ = builder.Property(c => c.Category).HasMaxLength(40).IsRequired();
        _ = builder.Property(c => c.EffectiveDate);
        _ = builder.Property(c => c.InitialEndDate);
        _ = builder.Property(c => c.RenewalType).HasMaxLength(32).IsRequired();
        _ = builder.Property(c => c.RenewalTermMonths);
        _ = builder.Property(c => c.TerminationNoticeDays);
        _ = builder.Property(c => c.LastValidCancellationDate);
        _ = builder.Property(c => c.TotalContractValue).HasPrecision(18, 4);
        _ = builder.Property(c => c.ConsumedContractValue).HasPrecision(18, 4);
        _ = builder.Property(c => c.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(c => c.IndexationRule).HasMaxLength(32).IsRequired();
        _ = builder.Property(c => c.IndexationPercentage).HasPrecision(8, 4);
        _ = builder.Property(c => c.LastIndexedAt);
        _ = builder.Property(c => c.NextIndexationDate);
        _ = builder.Property(c => c.Status).HasMaxLength(32).IsRequired();
        _ = builder.Property(c => c.RequiresDoubleSignatureArt1341);
        _ = builder.Property(c => c.GoverningLaw).HasMaxLength(24).IsRequired();
        _ = builder.Property(c => c.OwnerUserId);
        _ = builder.Property(c => c.DmsDocumentId);
        _ = builder.Property(c => c.SignatureEnvelopeId);
        _ = builder.Property(c => c.PrimarySignedAt);
        _ = builder.Property(c => c.DoubleSignatureArt1341SignedAt);
        _ = builder.Property(c => c.NoticeSentDate);
        _ = builder.Property(c => c.NoticeMethod).HasMaxLength(40);
        _ = builder.Property(c => c.NoticeProtocolReference).HasMaxLength(ClmContractAgreement.ProtocolMaxLength);
        _ = builder.Property(c => c.NoticeAttachmentId);
        _ = builder.Property(c => c.NoticeIsLate);
        _ = builder.Property(c => c.CurrentVersionNumber);
        _ = builder.Property(c => c.MetadataJson);
        _ = builder.Ignore(c => c.RemainingValue);
        _ = builder.Ignore(c => c.BurnDownPercentage);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(c => c.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(c => new { c.TenantId, c.ContractNumber }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(c => new { c.TenantId, c.Status });
        _ = builder.HasIndex(c => new { c.TenantId, c.LastValidCancellationDate });
        _ = builder.HasIndex(c => new { c.TenantId, c.Category });
        _ = builder.HasIndex(c => new { c.TenantId, c.LegalEntityId });
        _ = builder.HasIndex(c => new { c.TenantId, c.CounterpartyType, c.CounterpartyId });
    }
}
