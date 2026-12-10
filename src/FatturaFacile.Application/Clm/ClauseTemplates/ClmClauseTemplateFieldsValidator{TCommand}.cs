// <copyright file="ClmClauseTemplateFieldsValidator{TCommand}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Clm;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Clm.ClauseTemplates;

/// <summary>
/// The rules of the clause template forms (Laravel "SaveClmClauseTemplateRequest"): required on creation, "sometimes required"
/// on a change.
/// </summary>
/// <typeparam name="TCommand">The command type.</typeparam>
public abstract class ClmClauseTemplateFieldsValidator<TCommand> : AbstractValidator<TCommand>
    where TCommand : ClmClauseTemplateFields
{
    private const int MaxSortOrder = 65535;

    /// <summary>
    /// Initializes a new instance of the <see cref="ClmClauseTemplateFieldsValidator{TCommand}"/> class.
    /// </summary>
    /// <param name="isCreate">Whether the form creates a template (otherwise it changes one).</param>
    protected ClmClauseTemplateFieldsValidator(bool isCreate)
    {
        var needed = isCreate ? Presence.Required : Presence.RequiredWhenSent;
        this.Check((command, failures) =>
        {
            ContractRules.Text(failures, "code", command.Code, needed, ClmClauseTemplate.CodeMaxLength);
            ContractRules.OneOf(failures, "category", command.Category, needed, ClmClauseCategories.All);
            ContractRules.Text(failures, "title", command.Title, needed, ClmClauseTemplate.TitleMaxLength);
            ContractRules.Text(failures, "body", command.Body, needed, int.MaxValue);
            ContractRules.OneOf(failures, "governing_law", command.GoverningLaw, Presence.Optional, ClmGoverningLaws.All);
            ContractRules.WholeNumber(failures, "sort_order", command.SortOrder, Presence.Optional, min: 0);
            if (command.SortOrder.Value > MaxSortOrder)
            {
                ContractRules.Add(failures, "sort_order", "The sort order field must not be greater than " + MaxSortOrder.ToString(CultureInfo.InvariantCulture) + ".");
            }

            Translations(failures, "title_translations", command.TitleTranslations.Value, ClmClauseTemplate.TitleMaxLength);
            Translations(failures, "body_translations", command.BodyTranslations.Value, int.MaxValue);
        });
    }

    private static void Translations(ICollection<ValidationFailure> failures, string field, IReadOnlyDictionary<string, string?>? map, int maxLength)
    {
        if (map is null)
        {
            return;
        }

        foreach (var locale in ClmJson.TranslationLocales)
        {
            if (map.TryGetValue(locale, out var text) && text is { } value && value.Length > maxLength)
            {
                var key = field + "." + locale;
                ContractRules.Add(failures, key, $"The {ContractRules.Label(key)} field must not be greater than {maxLength.ToString(CultureInfo.InvariantCulture)} characters.");
            }
        }
    }
}
