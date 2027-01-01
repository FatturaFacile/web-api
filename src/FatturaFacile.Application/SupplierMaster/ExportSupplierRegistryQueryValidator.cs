// <copyright file="ExportSupplierRegistryQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>The rules of the registry export.</summary>
public sealed class ExportSupplierRegistryQueryValidator : AbstractValidator<ExportSupplierRegistryQuery>
{
    private static readonly string[] Formats = ["csv", "xlsx", "pdf"];

    /// <summary>Initializes a new instance of the <see cref="ExportSupplierRegistryQueryValidator"/> class.</summary>
    public ExportSupplierRegistryQueryValidator()
    {
        _ = RuleFor(q => q.Filter).SetValidator(new RegistryFilterValidator());
        _ = RuleFor(q => q.Format).Must(f => Formats.Contains(f, StringComparer.Ordinal)).OverridePropertyName("format");
    }
}
