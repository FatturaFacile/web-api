// <copyright file="HrDocumentAccessLogConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="DocumentAccessLog"/>.</summary>
public sealed class HrDocumentAccessLogConfiguration : IEntityTypeConfiguration<DocumentAccessLog>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DocumentAccessLog> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("hr_document_access_logs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.DeliveryId);
        _ = builder.Property(e => e.EmployeeId);
        _ = builder.Property(e => e.ActorUserId);
        _ = builder.Property(e => e.Action).HasMaxLength(32).IsRequired();
        _ = builder.Property(e => e.IpAddress).HasMaxLength(45);
        _ = builder.Property(e => e.UserAgent).HasMaxLength(500);
        _ = builder.Property(e => e.OccurredAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.DeliveryId });
    }
}
