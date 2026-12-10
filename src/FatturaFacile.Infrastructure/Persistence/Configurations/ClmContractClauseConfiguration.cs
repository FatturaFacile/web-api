// <copyright file="ClmContractClauseConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Clm;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ClmContractClause"/> to the Laravel table "clm_contract_agreement_clauses".
/// </summary>
public sealed class ClmContractClauseConfiguration : IEntityTypeConfiguration<ClmContractClause>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ClmContractClause> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("clm_contract_agreement_clauses");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(c => c.TenantId);
        _ = builder.Property(c => c.ContractId).IsRequired();
        _ = builder.Property(c => c.TemplateId).HasColumnName("clause_template_id");
        _ = builder.Property(c => c.ClauseCode).HasMaxLength(ClmClauseTemplate.CodeMaxLength).IsRequired();
        _ = builder.Property(c => c.Category).HasMaxLength(40).IsRequired();
        _ = builder.Property(c => c.Title).HasMaxLength(ClmClauseTemplate.TitleMaxLength).IsRequired();
        _ = builder.Property(c => c.Body).IsRequired();
        _ = builder.Property(c => c.IsOnerousArt1341);
        _ = builder.Property(c => c.IsCustomOverride);
        _ = builder.Property(c => c.ClauseVersion);
        _ = builder.Property(c => c.SortOrder);
        _ = builder.Property(c => c.Art1341AcknowledgedAt);
        _ = builder.Property(c => c.Art1341AcknowledgedBy).HasMaxLength(ClmContractAgreement.TitleMaxLength);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(c => c.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ClmContractAgreement>().WithMany().HasForeignKey(c => c.ContractId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(c => new { c.ContractId, c.SortOrder });
    }
}
