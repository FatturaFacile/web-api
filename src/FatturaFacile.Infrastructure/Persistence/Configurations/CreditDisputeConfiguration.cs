// <copyright file="CreditDisputeConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CreditManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CreditDispute"/> to the Laravel table "credit_disputes".</summary>
public sealed class CreditDisputeConfiguration : IEntityTypeConfiguration<CreditDispute>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CreditDispute> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("credit_disputes");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CustomerId);
        _ = builder.Property(e => e.CaseId);
        _ = builder.Property(e => e.InvoiceId);
        _ = builder.Property(e => e.DisputedAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.ReasonCode).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.OpenedOn);
        _ = builder.Property(e => e.ResolvedOn);
        _ = builder.Property(e => e.CreditedAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.Description);
        _ = builder.Property(e => e.ResolutionNote);
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
        _ = builder.HasIndex(e => e.CaseId);
    }
}
