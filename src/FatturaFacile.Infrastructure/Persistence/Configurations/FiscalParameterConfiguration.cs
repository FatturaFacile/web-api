// <copyright file="FiscalParameterConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="FiscalParameter"/> to the Laravel table "agc_fiscal_parameters".
/// </summary>
public sealed class FiscalParameterConfiguration : IEntityTypeConfiguration<FiscalParameter>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<FiscalParameter> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("agc_fiscal_parameters");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Code).HasMaxLength(FiscalParameterCodes.MaxLength).IsRequired();
        _ = builder.Property(e => e.MandateType).HasMaxLength(EnasarcoMandates.MaxLength);
        _ = builder.Property(e => e.Year);
        _ = builder.Property(e => e.Value).HasPrecision(16, 6);
        _ = builder.Property(e => e.Payload).HasConversion(PrivacyJsonConversions.JsonElementConverter, PrivacyJsonConversions.JsonElementComparer);
        _ = builder.Property(e => e.LabelKey).HasMaxLength(FiscalParameter.LabelKeyMaxLength);
        _ = builder.Ignore(e => e.IsOverride);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code, e.MandateType, e.Year });
    }
}
