// <copyright file="ContractDocumentVersionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ContractDocumentVersion"/> to the Laravel table "contract_document_versions". The contract is a customer
/// or a supplier contract, so it has no foreign key.
/// </summary>
public sealed class ContractDocumentVersionConfiguration : IEntityTypeConfiguration<ContractDocumentVersion>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ContractDocumentVersion> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("contract_document_versions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(v => v.TenantId);
        _ = builder.Property(v => v.ContractKind).HasMaxLength(16).IsRequired();
        _ = builder.Property(v => v.ContractId).IsRequired();
        _ = builder.Property(v => v.VersionNo);
        _ = builder.Property(v => v.Body).IsRequired();
        _ = builder.Property(v => v.Source).HasMaxLength(40).IsRequired();
        _ = builder.Property(v => v.TemplateId);
        _ = builder.Property(v => v.Variables);
        _ = builder.Property(v => v.RoundId);
        _ = builder.Property(v => v.AuthorId);
        _ = builder.Property(v => v.Notes).HasMaxLength(ContractDocumentVersion.NotesMaxLength);
        _ = builder.Property(v => v.BodyHash).HasMaxLength(64).IsRequired();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(v => v.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(v => new { v.ContractKind, v.ContractId, v.VersionNo }).IsUnique();
    }
}
