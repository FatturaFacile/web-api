// <copyright file="ChildcareSubsidyRuleConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Childcare;

/// <summary>Maps <see cref="ChildcareSubsidyRule"/> to the cc_subsidy_rules table.</summary>
public sealed class ChildcareSubsidyRuleConfiguration : IEntityTypeConfiguration<ChildcareSubsidyRule>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ChildcareSubsidyRule> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("cc_subsidy_rules");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.Property(e => e.Canton).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(150).IsRequired();
        _ = builder.Property(e => e.Method).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.ParametersJson).IsRequired();
        _ = builder.Property(e => e.SourceReference).HasMaxLength(500);
        _ = builder.HasIndex(e => new { e.TenantId, e.Canton, e.ValidFrom });
    }
}
