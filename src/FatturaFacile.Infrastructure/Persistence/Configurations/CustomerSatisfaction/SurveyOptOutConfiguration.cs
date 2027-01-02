// <copyright file="SurveyOptOutConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CustomerSatisfaction;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.CustomerSatisfaction;

/// <summary>
/// Mapping of <see cref="SurveyOptOut"/>.
/// </summary>
public sealed class SurveyOptOutConfiguration : IEntityTypeConfiguration<SurveyOptOut>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SurveyOptOut> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("survey_opt_outs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Channel).HasMaxLength(20);
        _ = builder.Property(e => e.Reason).HasMaxLength(255);
        _ = builder.HasIndex(e => new { e.TenantId, e.CustomerId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
