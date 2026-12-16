// <copyright file="CreditDunningStepConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CreditManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CreditDunningStep"/> to the Laravel table "credit_dunning_steps".</summary>
public sealed class CreditDunningStepConfiguration : IEntityTypeConfiguration<CreditDunningStep>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CreditDunningStep> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("credit_dunning_steps");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.StrategyId);
        _ = builder.Property(e => e.StepOrder);
        _ = builder.Property(e => e.Name).HasMaxLength(120).IsRequired();
        _ = builder.Property(e => e.DaysAfterDue);
        _ = builder.Property(e => e.Channel).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.TemplateKey).HasMaxLength(120);
        _ = builder.Property(e => e.FeeAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.Escalates);
        _ = builder.HasIndex(e => new { e.TenantId, e.StrategyId, e.StepOrder });
    }
}
