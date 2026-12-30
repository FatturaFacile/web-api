// <copyright file="ProcessingActivityFieldsValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Linq.Expressions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Associations;
using FluentValidation;

namespace FatturaFacile.Application.Associations.Privacy;

/// <summary>Validates the fields of a processing activity (Laravel "SaveProcessingActivityRequest").</summary>
internal sealed class ProcessingActivityFieldsValidator : AbstractValidator<ProcessingActivityFields>
{
    /// <summary>Initializes a new instance of the <see cref="ProcessingActivityFieldsValidator"/> class.</summary>
    /// <param name="creating">Whether the required fields must be present.</param>
    public ProcessingActivityFieldsValidator(bool creating)
    {
        Text(x => x.Name, "name", 255, creating);
        Text(x => x.Retention, "retention", 500, creating);
        Required(x => x.DataSubjects, "data_subjects", 255, creating);
        Required(x => x.DataCategories, "data_categories", 255, creating);
        Required(x => x.Purposes, "purposes", 500, creating);
        Required(x => x.LegalBases, "legal_bases", 100, creating);
        _ = RuleFor(x => x.LegalBases)
            .Must(v => v.Value?.All(b => AssociationProcessingActivity.AllowedLegalBases.Contains(b, StringComparer.Ordinal)) != false)
            .WithMessage("The selected legal basis is not valid.")
            .OverridePropertyName("legal_bases");
        Optional(x => x.CollectionMethods, "collection_methods", 20, 100);
        Optional(x => x.Recipients, "recipients", 50, 255);
        Longest(x => x.Description, "description", 5000);
        Longest(x => x.Storage, "storage", 2000);
        Longest(x => x.TransfersOutsideEu, "transfers_outside_eu", 500);
        Longest(x => x.SecurityMeasures, "security_measures", 5000);
        Longest(x => x.EndOfProcessing, "end_of_processing", 2000);
    }

    private static bool Items(IReadOnlyList<string> values, int most, int length) =>
        values.Count <= most && values.All(v => !string.IsNullOrWhiteSpace(v) && v.Length <= length);

    private void Text(Expression<Func<ProcessingActivityFields, Optional<string?>>> field, string name, int length, bool creating) =>
        _ = RuleFor(field)
            .Must(v => v.HasValue ? !string.IsNullOrWhiteSpace(v.Value) && v.Value.Length <= length : !creating)
            .WithMessage(string.Create(CultureInfo.InvariantCulture, $"The field is required and holds at most {length} characters."))
            .OverridePropertyName(name);

    private void Required(Expression<Func<ProcessingActivityFields, Optional<IReadOnlyList<string>?>>> field, string name, int length, bool creating) =>
        _ = RuleFor(field)
            .Must(v => v.HasValue ? v.Value is { Count: > 0 } list && Items(list, 50, length) : !creating)
            .WithMessage(string.Create(CultureInfo.InvariantCulture, $"Between 1 and 50 values of at most {length} characters are required."))
            .OverridePropertyName(name);

    private void Optional(Expression<Func<ProcessingActivityFields, Optional<IReadOnlyList<string>?>>> field, string name, int most, int length) =>
        _ = RuleFor(field)
            .Must(v => v.Value is null || Items(v.Value, most, length))
            .WithMessage(string.Create(CultureInfo.InvariantCulture, $"At most {most} values of at most {length} characters are allowed."))
            .OverridePropertyName(name);

    private void Longest(Expression<Func<ProcessingActivityFields, Optional<string?>>> field, string name, int length) =>
        _ = RuleFor(field)
            .Must(v => v.Value is null || v.Value.Length <= length)
            .WithMessage(string.Create(CultureInfo.InvariantCulture, $"The field holds at most {length} characters."))
            .OverridePropertyName(name);
}
