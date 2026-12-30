// <copyright file="ChildcareMessageConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Childcare;

/// <summary>Maps <see cref="ChildcareMessage"/> to the cc_messages table.</summary>
public sealed class ChildcareMessageConfiguration : IEntityTypeConfiguration<ChildcareMessage>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ChildcareMessage> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("cc_messages");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.Property(e => e.Direction).HasMaxLength(12).IsRequired();
        _ = builder.Property(e => e.BodyProtected).IsRequired();
        _ = builder.HasOne<ChildcareChild>().WithMany().HasForeignKey(e => e.ChildId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.ChildId, e.CreatedAt });
    }
}
