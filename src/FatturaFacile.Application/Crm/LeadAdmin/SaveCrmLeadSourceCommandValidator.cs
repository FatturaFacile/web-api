// <copyright file="SaveCrmLeadSourceCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FatturaFacile.Domain.Crm;
using FluentValidation;

namespace FatturaFacile.Application.Crm.LeadAdmin;

/// <summary>Validates <see cref="SaveCrmLeadSourceCommand"/>.</summary>
public sealed partial class SaveCrmLeadSourceCommandValidator : AbstractValidator<SaveCrmLeadSourceCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveCrmLeadSourceCommandValidator"/> class.</summary>
    public SaveCrmLeadSourceCommandValidator()
    {
        _ = RuleFor(c => c.Code).NotEmpty().When(c => c.Id is null).OverridePropertyName("code");
        _ = RuleFor(c => c.Code).MaximumLength(50).Must(v => v is null || CodePattern.IsMatch(v)).OverridePropertyName("code").WithMessage("The code is not valid.");
        _ = RuleFor(c => c.Name).NotEmpty().When(c => c.Id is null).OverridePropertyName("name");
        _ = RuleFor(c => c.Name).MaximumLength(100).OverridePropertyName("name");
        _ = RuleFor(c => c.Type).Must(v => v is null || CrmLeadSourceTypes.All.Contains(v, StringComparer.Ordinal)).OverridePropertyName("type").WithMessage("The type is not valid.");
        _ = RuleFor(c => c.AllowedOrigins.Value)
            .Must(v => v is null || (v.Count <= 20 && v.TrueForAll(o => o.Length <= 255 && OriginPattern.IsMatch(o))))
            .OverridePropertyName("allowed_origins")
            .WithMessage("Each origin must be like https://example.com.");
        _ = RuleFor(c => c.FieldMapping.Value)
            .Must(v => v is null || (v.Count <= 100 && v.All(p => p.Key.Length <= 100 && p.Value.Length <= 100)))
            .OverridePropertyName("field_mapping")
            .WithMessage("The field mapping is not valid.");
        _ = RuleFor(c => c.DefaultProductLine.Value).MaximumLength(100).OverridePropertyName("default_product_line");
    }

    [GeneratedRegex("^[A-Za-z0-9_.-]+$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex CodePattern { get; }

    [GeneratedRegex(@"^https?://[^\s/]+$", RegexOptions.CultureInvariant | RegexOptions.IgnoreCase, matchTimeoutMilliseconds: 1000)]
    private static partial Regex OriginPattern { get; }
}
