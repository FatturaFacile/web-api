// <copyright file="LegalDeadlineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CertifiedMail;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.CertifiedMail;

/// <summary>
/// Maps <see cref="LegalDeadline"/> to the extracted_legal_deadlines table.
/// </summary>
public sealed class LegalDeadlineConfiguration : IEntityTypeConfiguration<LegalDeadline>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<LegalDeadline> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("extracted_legal_deadlines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.RuleCode).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.OffsetUnit).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.CalendarJurisdiction).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.UrgencyLevel).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.ResolutionNote).HasMaxLength(2000);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<CertifiedMessage>().WithMany().HasForeignKey(e => e.MessageId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Status, e.DueAt });
        _ = builder.HasIndex(e => new { e.TenantId, e.MessageId });
    }
}
