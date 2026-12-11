// <copyright file="SaveContractTemplateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.RegularExpressions;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.ContractAuthoring;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.ContractAuthoring.Templates;

/// <summary>
/// Validates <see cref="SaveContractTemplateCommand"/> (Laravel "SaveTemplateRequest"): the name and the clauses are required on
/// creation and, when sent, on a change; the clauses are checked against the library when the template is saved.
/// </summary>
public sealed partial class SaveContractTemplateCommandValidator : AbstractValidator<SaveContractTemplateCommand>
{
    /// <summary>The most variables a template declares.</summary>
    public const int MaxVariables = 100;

    /// <summary>The most clauses a template holds.</summary>
    public const int MaxClauses = 200;

    /// <summary>The longest variable key.</summary>
    public const int KeyMaxLength = 60;

    /// <summary>The longest variable label.</summary>
    public const int LabelMaxLength = 120;

    /// <summary>The longest variable default.</summary>
    public const int DefaultMaxLength = 500;

    /// <summary>
    /// Initializes a new instance of the <see cref="SaveContractTemplateCommandValidator"/> class.
    /// </summary>
    public SaveContractTemplateCommandValidator()
    {
        this.Check((command, failures) =>
        {
            var presence = command.Id is null ? Presence.Required : Presence.RequiredWhenSent;
            ContractRules.Text(failures, "name", command.Name, presence, ContractTemplate.NameMaxLength);
            ContractRules.OneOf(failures, "contract_kind", command.ContractKind, Presence.Optional, ContractKinds.All);
            ContractRules.OneOf(failures, "status", command.Status, command.Id is null ? Presence.Optional : Presence.RequiredWhenSent, ContractTemplateStatuses.All);
            CheckVariables(failures, command);
            CheckClauses(failures, command, presence);
        });
    }

    [GeneratedRegex("^[A-Za-z0-9_.-]+$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex KeyPattern { get; }

    private static string At(string list, int index, string field) =>
        string.Create(CultureInfo.InvariantCulture, $"{list}.{index}.{field}");

    private static void CheckVariables(ICollection<ValidationFailure> failures, SaveContractTemplateCommand command)
    {
        var variables = command.Variables.Value;
        if (variables is null)
        {
            return;
        }

        if (variables.Count > MaxVariables)
        {
            ContractRules.Add(failures, "variables", $"The variables field must not have more than {MaxVariables.ToString(CultureInfo.InvariantCulture)} items.");
        }

        var seen = new HashSet<string>(StringComparer.Ordinal);
        for (var index = 0; index < variables.Count; index++)
        {
            var variable = variables[index];
            var keyField = At("variables", index, "key");
            if (string.IsNullOrWhiteSpace(variable.Key))
            {
                ContractRules.Add(failures, keyField, $"The {ContractRules.Label(keyField)} field is required.");
            }
            else if (variable.Key.Length > KeyMaxLength)
            {
                ContractRules.Add(failures, keyField, $"The {ContractRules.Label(keyField)} field must not be greater than {KeyMaxLength.ToString(CultureInfo.InvariantCulture)} characters.");
            }
            else if (!KeyPattern.IsMatch(variable.Key))
            {
                ContractRules.Add(failures, keyField, $"The {ContractRules.Label(keyField)} field format is invalid.");
            }
            else if (!seen.Add(variable.Key))
            {
                ContractRules.Add(failures, keyField, $"The {ContractRules.Label(keyField)} field has a duplicate value.");
            }

            CheckLength(failures, At("variables", index, "label"), variable.Label, LabelMaxLength);
            CheckLength(failures, At("variables", index, "default"), variable.Default, DefaultMaxLength);
        }
    }

    private static void CheckLength(ICollection<ValidationFailure> failures, string field, string? value, int maxLength)
    {
        if (value is not null && value.Length > maxLength)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must not be greater than {maxLength.ToString(CultureInfo.InvariantCulture)} characters.");
        }
    }

    private static void CheckClauses(ICollection<ValidationFailure> failures, SaveContractTemplateCommand command, Presence presence)
    {
        var clauses = command.Clauses.Value;
        if (clauses is null)
        {
            if (command.Clauses.HasValue || presence == Presence.Required)
            {
                ContractRules.Add(failures, "clauses", "The clauses field is required.");
            }

            return;
        }

        if (clauses.Count == 0)
        {
            ContractRules.Add(failures, "clauses", "The clauses field must have at least 1 items.");
        }
        else if (clauses.Count > MaxClauses)
        {
            ContractRules.Add(failures, "clauses", $"The clauses field must not have more than {MaxClauses.ToString(CultureInfo.InvariantCulture)} items.");
        }

        for (var index = 0; index < clauses.Count; index++)
        {
            if (clauses[index].ClauseId is null)
            {
                var field = At("clauses", index, "clause_id");
                ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field is required.");
            }
        }
    }
}
