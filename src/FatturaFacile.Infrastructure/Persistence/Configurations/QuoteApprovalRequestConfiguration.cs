// <copyright file="QuoteApprovalRequestConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="QuoteApprovalRequest"/> to "quote_approval_requests".
/// </summary>
public sealed class QuoteApprovalRequestConfiguration : IEntityTypeConfiguration<QuoteApprovalRequest>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<QuoteApprovalRequest> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("quote_approval_requests");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(r => r.TenantId);
        _ = builder.Property(r => r.QuoteId).IsRequired();
        _ = builder.Property(r => r.Level);
        _ = builder.Property(r => r.RequiredRole).HasMaxLength(50).IsRequired();
        _ = builder.Property(r => r.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(r => r.Triggers);
        _ = builder.Property(r => r.RequestedBy);
        _ = builder.Property(r => r.ApprovedBy);
        _ = builder.Property(r => r.RejectedBy);
        _ = builder.Property(r => r.DecidedAt);
        _ = builder.Property(r => r.RejectionReason);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(r => r.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Quote>().WithMany().HasForeignKey(r => r.QuoteId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(r => new { r.QuoteId, r.Status });
    }
}
