// <copyright file="StatementSchemeConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="StatementScheme"/> to "gl_statement_schemes".
/// </summary>
public sealed class StatementSchemeConfiguration : IEntityTypeConfiguration<StatementScheme>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<StatementScheme> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("gl_statement_schemes");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(s => s.TenantId);
        _ = builder.Property(s => s.Name).HasMaxLength(StatementSchemeRules.NameMaxLength).IsRequired();
        _ = builder.Property(s => s.StatementType).HasMaxLength(StatementSchemeRules.RowCodeMaxLength).IsRequired();
        _ = builder.Property(s => s.Description).HasMaxLength(StatementSchemeRules.DescriptionMaxLength);
        _ = builder.Property(s => s.IsActive);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(s => s.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(s => s.TenantId);
    }
}
