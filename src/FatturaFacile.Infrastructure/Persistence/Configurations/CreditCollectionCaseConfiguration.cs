// <copyright file="CreditCollectionCaseConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CreditManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CreditCollectionCase"/> to the Laravel table "credit_collection_cases".</summary>
public sealed class CreditCollectionCaseConfiguration : IEntityTypeConfiguration<CreditCollectionCase>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CreditCollectionCase> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("credit_collection_cases");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CustomerId);
        _ = builder.Property(e => e.CaseNumber).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Priority).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.CollectorId);
        _ = builder.Property(e => e.StrategyId);
        _ = builder.Property(e => e.CurrentStepOrder);
        _ = builder.Property(e => e.OutstandingAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.OpenedOn);
        _ = builder.Property(e => e.NextActionOn);
        _ = builder.Property(e => e.ClosedOn);
        _ = builder.Property(e => e.Notes);
        _ = builder.Ignore(e => e.IsClosed);
        _ = builder.HasIndex(e => new { e.TenantId, e.CaseNumber }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.CustomerId });
        _ = builder.HasIndex(e => e.CollectorId);
    }
}
