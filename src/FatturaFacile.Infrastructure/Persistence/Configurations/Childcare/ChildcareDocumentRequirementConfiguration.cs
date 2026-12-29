// <copyright file="ChildcareDocumentRequirementConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Childcare;

/// <summary>Maps <see cref="ChildcareDocumentRequirement"/> to the cc_document_requirements table.</summary>
public sealed class ChildcareDocumentRequirementConfiguration : IEntityTypeConfiguration<ChildcareDocumentRequirement>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ChildcareDocumentRequirement> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("cc_document_requirements");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.Property(e => e.Name).HasMaxLength(150).IsRequired();
        _ = builder.HasIndex(e => new { e.TenantId, e.Name });
    }
}
