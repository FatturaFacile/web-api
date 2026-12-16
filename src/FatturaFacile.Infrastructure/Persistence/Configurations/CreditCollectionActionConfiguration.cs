// <copyright file="CreditCollectionActionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CreditManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CreditCollectionAction"/> to the Laravel table "credit_collection_actions".</summary>
public sealed class CreditCollectionActionConfiguration : IEntityTypeConfiguration<CreditCollectionAction>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CreditCollectionAction> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("credit_collection_actions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CaseId);
        _ = builder.Property(e => e.StepId);
        _ = builder.Property(e => e.ActionType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Channel).HasMaxLength(30);
        _ = builder.Property(e => e.PerformedOn);
        _ = builder.Property(e => e.PerformedBy);
        _ = builder.Property(e => e.FeeAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.Outcome);
        _ = builder.HasIndex(e => new { e.TenantId, e.CaseId });
    }
}
