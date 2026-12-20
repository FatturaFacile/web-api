// <copyright file="PreservationProcedureDossierConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DigitalPreservation;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PreservationProcedureDossier"/> to the preservation_procedure_dossiers table.</summary>
public sealed class PreservationProcedureDossierConfiguration : IEntityTypeConfiguration<PreservationProcedureDossier>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PreservationProcedureDossier> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("preservation_procedure_dossiers");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Version);
        _ = builder.Property(e => e.Title).HasMaxLength(200);
        _ = builder.Property(e => e.OrganisationDescription);
        _ = builder.Property(e => e.Responsibilities);
        _ = builder.Property(e => e.ProcessDescription);
        _ = builder.Property(e => e.TechnicalDescription);
        _ = builder.Property(e => e.SecurityMeasures);
        _ = builder.Property(e => e.PeriodicCheckPolicy);
        _ = builder.Property(e => e.ValidFrom);
        _ = builder.Property(e => e.Status).HasMaxLength(20);
        _ = builder.Property(e => e.ContentSha256).HasMaxLength(64);
        _ = builder.Property(e => e.ApprovedBy);
        _ = builder.Property(e => e.ApprovedAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.Version }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
    }
}
