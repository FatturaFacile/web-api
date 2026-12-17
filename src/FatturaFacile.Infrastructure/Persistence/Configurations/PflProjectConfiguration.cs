// <copyright file="PflProjectConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PflProject"/>.</summary>
public sealed class PflProjectConfiguration : IEntityTypeConfiguration<PflProject>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PflProject> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("pfl_projects");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.ProjectCode).HasMaxLength(50).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Description);
        _ = builder.Property(e => e.LegalEntityId);
        _ = builder.Property(e => e.CustomerId);
        _ = builder.Property(e => e.ProjectManagerUserId);
        _ = builder.Property(e => e.ProjectType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.BillingModel).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.CostCenterId);
        _ = builder.Property(e => e.StartDate);
        _ = builder.Property(e => e.TargetEndDate);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.CupCode).HasMaxLength(30);
        _ = builder.Property(e => e.CigCode).HasMaxLength(30);
        _ = builder.Property(e => e.ContractNumber).HasMaxLength(64);
        _ = builder.Property(e => e.ConventionCode).HasMaxLength(64);
        _ = builder.Property(e => e.PaDocumentType).HasMaxLength(30);
        _ = builder.Property(e => e.IsTemplate);
        _ = builder.Property(e => e.TemplateName).HasMaxLength(255);
        _ = builder.Property(e => e.PlannedHours).HasPrecision(18, 2);
        _ = builder.Property(e => e.ActualHours).HasPrecision(18, 2);
        _ = builder.Property(e => e.PlannedCost).HasPrecision(18, 2);
        _ = builder.Property(e => e.ActualCost).HasPrecision(18, 2);
        _ = builder.Property(e => e.PlannedRevenue).HasPrecision(18, 2);
        _ = builder.Property(e => e.PercentComplete).HasPrecision(5, 2);
        _ = builder.HasIndex(e => new { e.TenantId, e.CompanyId, e.ProjectCode }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.IsTemplate });
    }
}
