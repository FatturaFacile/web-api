// <copyright file="SbcPostDeliverySurveyConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales.BoundedContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SbcPostDeliverySurvey"/> to "sbc_post_delivery_surveys". The tenant cascades on delete.
/// </summary>
public sealed class SbcPostDeliverySurveyConfiguration : IEntityTypeConfiguration<SbcPostDeliverySurvey>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SbcPostDeliverySurvey> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sbc_post_delivery_surveys");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId).HasColumnName("tenant_id");
        _ = builder.Property(e => e.DossierId).HasColumnName("dossier_id");
        _ = builder.Property(e => e.DdtInvoiceId).HasColumnName("ddt_invoice_id");
        _ = builder.Property(e => e.SurveyCode).HasColumnName("survey_code").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.TriggerEvent).HasColumnName("trigger_event").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.NpsScore).HasColumnName("nps_score");
        _ = builder.Property(e => e.CsatScore).HasColumnName("csat_score");
        _ = builder.Property(e => e.CesScore).HasColumnName("ces_score");
        _ = builder.Property(e => e.NpsClassification).HasColumnName("nps_classification").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.DetractorRecoveryAlertTriggered).HasColumnName("detractor_recovery_alert_triggered");
        _ = builder.Property(e => e.RecoveryActionOwner).HasColumnName("recovery_action_owner").HasMaxLength(255);
        _ = builder.Property(e => e.RecoveryResolutionStatus).HasColumnName("recovery_resolution_status").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Iso9001ClauseRef).HasColumnName("iso9001_clause_ref").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Iso9001SatisfactionIndex).HasColumnName("iso9001_satisfaction_index").HasPrecision(18, 2);
        _ = builder.Property(e => e.VerbatimFeedback).HasColumnName("verbatim_feedback");
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.TenantId);
    }
}
