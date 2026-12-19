// <copyright file="TemplateDataBindingFieldConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PrintDesigner;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="TemplateDataBindingField"/> to the template_data_binding_fields table.</summary>
public sealed class TemplateDataBindingFieldConfiguration : IEntityTypeConfiguration<TemplateDataBindingField>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TemplateDataBindingField> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("template_data_binding_fields");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.DocumentType).HasMaxLength(40);
        _ = builder.Property(e => e.FieldPath).HasMaxLength(200);
        _ = builder.Property(e => e.Category).HasMaxLength(40);
        _ = builder.Property(e => e.TranslationKey).HasMaxLength(200);
        _ = builder.Property(e => e.DataType).HasMaxLength(30);
        _ = builder.Property(e => e.CalculationFormula);
        _ = builder.Property(e => e.ConditionalVisibilityExpression);
        _ = builder.Property(e => e.LocalizedFormatRuleJson);
        _ = builder.Property(e => e.IsSystem);
        _ = builder.Ignore(e => e.Path);
        _ = builder.HasIndex(e => e.FieldPath);
    }
}
