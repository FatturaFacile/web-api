// <copyright file="MarginOverrideApprovalConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Pricing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="MarginOverrideApproval"/> to "margin_override_approvals". The document has no foreign key: it is a quote
/// or an order depending on its type.
/// </summary>
public sealed class MarginOverrideApprovalConfiguration : IEntityTypeConfiguration<MarginOverrideApproval>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<MarginOverrideApproval> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("margin_override_approvals");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(a => a.TenantId);
        _ = builder.Property(a => a.DocumentType).HasMaxLength(30).IsRequired();
        _ = builder.Property(a => a.DocumentId);
        _ = builder.Property(a => a.CalculatedMarginPercent).HasPrecision(7, 2);
        _ = builder.Property(a => a.ThresholdPercent).HasPrecision(7, 2);
        _ = builder.Property(a => a.ApprovedByUserId);
        _ = builder.Property(a => a.ApprovedAt);
        _ = builder.Property(a => a.Notes).HasMaxLength(MarginOverrideApproval.NotesMaxLength);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(a => a.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(a => new { a.TenantId, a.DocumentType, a.DocumentId });
    }
}
