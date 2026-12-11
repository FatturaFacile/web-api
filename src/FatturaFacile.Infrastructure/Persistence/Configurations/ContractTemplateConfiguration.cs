// <copyright file="ContractTemplateConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ContractTemplate"/> to the Laravel table "contract_templates".
/// </summary>
public sealed class ContractTemplateConfiguration : IEntityTypeConfiguration<ContractTemplate>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ContractTemplate> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("contract_templates");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(t => t.TenantId);
        _ = builder.Property(t => t.Name).HasMaxLength(ContractTemplate.NameMaxLength).IsRequired();
        _ = builder.Property(t => t.ContractKind).HasMaxLength(20);
        _ = builder.Property(t => t.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(t => t.Variables);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(t => t.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(t => new { t.TenantId, t.Status });
    }
}
