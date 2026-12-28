// <copyright file="AssociationLegalParameterConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Associations;

/// <summary>
/// Maps <see cref="AssociationLegalParameter"/> to the assoc_legal_parameters table.
/// </summary>
public sealed class AssociationLegalParameterConfiguration : IEntityTypeConfiguration<AssociationLegalParameter>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssociationLegalParameter> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assoc_legal_parameters");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.Code).HasMaxLength(80).IsRequired();
        _ = builder.Property(e => e.Value).HasMaxLength(100).IsRequired();
        _ = builder.Property(e => e.SourceReference).HasMaxLength(500);
        _ = builder.Property(e => e.Notes).HasMaxLength(2000);
        _ = builder.HasIndex(e => e.TenantId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
