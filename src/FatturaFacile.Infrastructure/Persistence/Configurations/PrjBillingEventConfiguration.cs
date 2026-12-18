// <copyright file="PrjBillingEventConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PrjBillingEvent"/>.</summary>
public sealed class PrjBillingEventConfiguration : IEntityTypeConfiguration<PrjBillingEvent>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PrjBillingEvent> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("prj_billing_events");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.ProjectId);
        _ = builder.Property(e => e.EventType).HasMaxLength(32).IsRequired();
        _ = builder.Property(e => e.SourceReferenceId);
        _ = builder.Property(e => e.BillingAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.Status).HasMaxLength(16).IsRequired();
        _ = builder.Property(e => e.InvoiceId);
        _ = builder.HasIndex(e => new { e.TenantId, e.ProjectId });
    }
}
