// <copyright file="CpqCommentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Quoting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="CpqComment"/> to "cpq_comments". The comments go with their quote revision.
/// </summary>
public sealed class CpqCommentConfiguration : IEntityTypeConfiguration<CpqComment>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CpqComment> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("cpq_comments");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(c => c.TenantId);
        _ = builder.Property(c => c.QuoteId);
        _ = builder.Property(c => c.LineId);
        _ = builder.Property(c => c.AuthorType).HasMaxLength(12).IsRequired();
        _ = builder.Property(c => c.AuthorName).HasMaxLength(190);
        _ = builder.Property(c => c.Body).IsRequired();

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(c => c.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<CpqQuote>().WithMany().HasForeignKey(c => c.QuoteId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(c => new { c.TenantId, c.QuoteId });
    }
}
