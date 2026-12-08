// <copyright file="EbillParticipantLookupConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SwissEbill;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="EbillParticipantLookup"/> to the Laravel table "ebill_participant_lookups".
/// </summary>
public sealed class EbillParticipantLookupConfiguration : IEntityTypeConfiguration<EbillParticipantLookup>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<EbillParticipantLookup> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("ebill_participant_lookups");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.LookupType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.LookupKeyHash).HasMaxLength(64).IsRequired();
        _ = builder.Property(e => e.Found);
        _ = builder.Property(e => e.Result)
            .HasConversion(JsonColumnConversions.JsonMapConverter, JsonColumnConversions.JsonMapComparer);
        _ = builder.Property(e => e.FetchedAt);
        _ = builder.Property(e => e.ExpiresAt);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.LookupType, e.LookupKeyHash }).IsUnique();
    }
}
