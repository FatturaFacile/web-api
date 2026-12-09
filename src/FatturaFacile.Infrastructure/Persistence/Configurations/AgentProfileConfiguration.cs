// <copyright file="AgentProfileConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="AgentProfile"/> to the Laravel table "agc_agent_profiles".
/// </summary>
public sealed class AgentProfileConfiguration : IEntityTypeConfiguration<AgentProfile>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AgentProfile> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("agc_agent_profiles");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.SalesRepresentativeId);
        _ = builder.Property(e => e.AgentType).HasMaxLength(AgentTypes.MaxLength).IsRequired();
        _ = builder.Property(e => e.FiscalRegime).HasMaxLength(FiscalRegimes.MaxLength).IsRequired();
        _ = builder.Property(e => e.EnasarcoMandate).HasMaxLength(EnasarcoMandates.MaxLength);
        _ = builder.Property(e => e.ParentAgentProfileId);
        _ = builder.Property(e => e.ParentSplitMode).HasMaxLength(SplitModes.MaxLength);
        _ = builder.Property(e => e.ParentSplitValue).HasPrecision(7, 4);
        _ = builder.Property(e => e.AccrualBasis).HasMaxLength(AccrualBases.MaxLength).IsRequired();
        _ = builder.Property(e => e.DefaultRate).HasPrecision(7, 4);
        _ = builder.Property(e => e.SettlementChannel).HasMaxLength(SettlementChannels.MaxLength).IsRequired();
        _ = builder.Property(e => e.HasOwnOrganization);
        _ = builder.Property(e => e.VatApplies);
        _ = builder.Property(e => e.FirrEnabled);
        _ = builder.Property(e => e.EnasarcoRegistrationNumber).HasMaxLength(AgentProfile.RegistrationNumberMaxLength);
        _ = builder.Property(e => e.TaxCode).HasMaxLength(AgentProfile.FiscalCodeMaxLength);
        _ = builder.Property(e => e.VatNumber).HasMaxLength(AgentProfile.FiscalCodeMaxLength);
        _ = builder.Property(e => e.ContractStart);
        _ = builder.Property(e => e.ContractEnd);
        _ = builder.Property(e => e.Notes);
        _ = builder.Property(e => e.IsActive);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<SalesRepresentative>().WithMany().HasForeignKey(e => e.SalesRepresentativeId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.SalesRepresentativeId }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.ParentAgentProfileId });
    }
}
