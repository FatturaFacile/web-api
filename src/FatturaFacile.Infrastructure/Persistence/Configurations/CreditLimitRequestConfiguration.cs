// <copyright file="CreditLimitRequestConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CreditManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CreditLimitRequest"/> to the Laravel table "credit_limit_requests".</summary>
public sealed class CreditLimitRequestConfiguration : IEntityTypeConfiguration<CreditLimitRequest>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CreditLimitRequest> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("credit_limit_requests");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CustomerId);
        _ = builder.Property(e => e.CurrentLimit).HasPrecision(15, 2);
        _ = builder.Property(e => e.RequestedLimit).HasPrecision(15, 2);
        _ = builder.Property(e => e.ProposedLimit).HasPrecision(15, 2);
        _ = builder.Property(e => e.ApprovedLimit).HasPrecision(15, 2);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.ScoreId);
        _ = builder.Property(e => e.Reason).HasMaxLength(2000);
        _ = builder.Property(e => e.RequestedBy);
        _ = builder.Property(e => e.DecidedBy);
        _ = builder.Property(e => e.DecidedAt);
        _ = builder.Property(e => e.DecisionNote).HasMaxLength(2000);
        _ = builder.Property(e => e.ValidUntil);
        _ = builder.HasIndex(e => new { e.TenantId, e.CustomerId, e.Status });
    }
}
