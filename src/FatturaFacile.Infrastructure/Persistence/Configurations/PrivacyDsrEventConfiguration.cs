// <copyright file="PrivacyDsrEventConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Privacy;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PrivacyDsrEvent"/> to "privacy_dsr_events".
/// </summary>
public sealed class PrivacyDsrEventConfiguration : IEntityTypeConfiguration<PrivacyDsrEvent>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PrivacyDsrEvent> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("privacy_dsr_events");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(x => x.TenantId);
        _ = builder.Property(x => x.RequestId);
        _ = builder.Property(x => x.Event).HasMaxLength(PrivacyDsrEvent.EventMaxLength).IsRequired();
        _ = builder.Property(x => x.FromStatus).HasMaxLength(40);
        _ = builder.Property(x => x.ToStatus).HasMaxLength(40);
        _ = builder.Property(x => x.ActorId);
        _ = builder.Property(x => x.Note);
        _ = builder.HasOne<PrivacyDataSubjectRequest>().WithMany().HasForeignKey(x => x.RequestId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(x => x.RequestId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
