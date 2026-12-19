// <copyright file="DmsApprovalTemplateConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="DmsApprovalTemplate"/> to the dms_approval_templates table.</summary>
public sealed class DmsApprovalTemplateConfiguration : IEntityTypeConfiguration<DmsApprovalTemplate>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DmsApprovalTemplate> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("dms_approval_templates");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Name).HasMaxLength(160);
        _ = builder.Property(e => e.DocumentType).HasMaxLength(60);
        _ = builder.Property(e => e.IsActive);
        _ = builder.HasIndex(e => e.TenantId);
    }
}
