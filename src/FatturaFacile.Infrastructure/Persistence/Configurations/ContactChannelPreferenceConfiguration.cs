// <copyright file="ContactChannelPreferenceConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Communication;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ContactChannelPreference"/> to "comm_contact_preferences".</summary>
public sealed class ContactChannelPreferenceConfiguration : IEntityTypeConfiguration<ContactChannelPreference>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ContactChannelPreference> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("comm_contact_preferences");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ContactId);
        _ = builder.Property(e => e.Channel).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.IsOptedOut);
        _ = builder.Property(e => e.Reason).HasMaxLength(255);
        _ = builder.Property(e => e.ChangedAt);
        _ = builder.Property(e => e.ChangedBy);
        _ = builder.HasIndex(e => new { e.TenantId, e.ContactId, e.Channel }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
