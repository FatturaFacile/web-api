// <copyright file="EmailBlacklistEntryConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Reports;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="EmailBlacklistEntry"/> to the Laravel table "email_blacklist": one entry per address in a company, plus the
/// global entries without tenant.
/// </summary>
public sealed class EmailBlacklistEntryConfiguration : IEntityTypeConfiguration<EmailBlacklistEntry>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<EmailBlacklistEntry> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("email_blacklist");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Email).HasMaxLength(EmailBlacklistEntry.EmailMaxLength).IsRequired();
        _ = builder.Property(e => e.Reason).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Notes).HasMaxLength(EmailBlacklistEntry.NotesMaxLength);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Email }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => e.Email);
    }
}
