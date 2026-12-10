// <copyright file="ContractCommentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ContractComment"/> to the Laravel table "contract_comments".
/// </summary>
public sealed class ContractCommentConfiguration : IEntityTypeConfiguration<ContractComment>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ContractComment> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("contract_comments");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(c => c.TenantId);
        _ = builder.Property(c => c.DocumentVersionId).IsRequired();
        _ = builder.Property(c => c.AuthorId);
        _ = builder.Property(c => c.LineNumber);
        _ = builder.Property(c => c.Body).IsRequired();
        _ = builder.Property(c => c.Status).HasMaxLength(16).IsRequired();
        _ = builder.Property(c => c.ResolvedBy);
        _ = builder.Property(c => c.ResolvedAt);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(c => c.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ContractDocumentVersion>().WithMany().HasForeignKey(c => c.DocumentVersionId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(c => new { c.DocumentVersionId, c.Status });
    }
}
