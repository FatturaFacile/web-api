// <copyright file="SurveyDispatchConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CustomerSatisfaction;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.CustomerSatisfaction;

/// <summary>
/// Mapping of <see cref="SurveyDispatch"/>.
/// </summary>
public sealed class SurveyDispatchConfiguration : IEntityTypeConfiguration<SurveyDispatch>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SurveyDispatch> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("survey_dispatches");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.TriggerEvent).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.SourceEntityType).HasMaxLength(SurveyDispatch.SourceTypeMaxLength);
        _ = builder.Property(e => e.Channel).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Locale).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.DispatchToken).HasMaxLength(64).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.ThrottleReason).HasMaxLength(30);
        _ = builder.Property(e => e.Metadata).HasSnakeCaseJsonConversion();
        _ = builder.HasIndex(e => e.DispatchToken).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.CustomerId, e.CreatedAt });
        _ = builder.HasIndex(e => new { e.TenantId, e.Status, e.ScheduledFor });
        _ = builder.HasIndex(e => new { e.TenantId, e.SourceEntityType, e.SourceEntityId });
        _ = builder.HasIndex(e => e.SurveyTemplateId);
        _ = builder.HasOne<SurveyTemplate>().WithMany().HasForeignKey(e => e.SurveyTemplateId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
