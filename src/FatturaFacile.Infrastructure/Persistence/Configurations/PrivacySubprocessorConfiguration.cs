// <copyright file="PrivacySubprocessorConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Privacy;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PrivacySubprocessor"/> to "privacy_subprocessors".
/// </summary>
public sealed class PrivacySubprocessorConfiguration : IEntityTypeConfiguration<PrivacySubprocessor>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PrivacySubprocessor> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("privacy_subprocessors");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(x => x.TenantId);
        _ = builder.Property(x => x.Name).HasMaxLength(PrivacySubprocessor.NameMaxLength).IsRequired();
        _ = builder.Property(x => x.ServiceType).HasMaxLength(PrivacySubprocessor.ServiceTypeMaxLength).IsRequired();
        _ = builder.Property(x => x.CountryCode).HasMaxLength(2).IsRequired();
        _ = builder.Property(x => x.IsAdequateCountryNlpd);
        _ = builder.Property(x => x.SafeguardMechanism).HasMaxLength(PrivacySubprocessor.SafeguardMaxLength);
        _ = builder.Property(x => x.DpaSignedAt);
        _ = builder.Property(x => x.IsActive);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
