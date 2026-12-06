// <copyright file="SaveAccountingTemplateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.AccountingTemplates;

/// <summary>
/// Validates <see cref="SaveAccountingTemplateCommand"/> with the rules of Laravel "StoreAccountingTemplateRequest": the fields
/// are required on a creation and only checked when sent on a change.
/// </summary>
public sealed class SaveAccountingTemplateCommandValidator : AbstractValidator<SaveAccountingTemplateCommand>
{
    private readonly IRepository<AccountingTemplate> _templates;
    private readonly ITenantProvider _tenant;

    /// <summary>
    /// Initializes a new instance of the <see cref="SaveAccountingTemplateCommandValidator"/> class.
    /// </summary>
    /// <param name="templates">The template repository.</param>
    /// <param name="tenant">The tenant provider.</param>
    public SaveAccountingTemplateCommandValidator(IRepository<AccountingTemplate> templates, ITenantProvider tenant)
    {
        _templates = templates;
        _tenant = tenant;

        _ = When(c => c.Id is null || c.Code.HasValue, () =>
            RuleFor(c => c.Code.Value)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("The code field is required.")
                .MaximumLength(AccountingTemplateRules.CodeMaxLength)
                .WithMessage($"The code field must not be greater than {AccountingTemplateRules.CodeMaxLength} characters.")
                .Must(AccountingTemplateRules.IsCode)
                .WithMessage("The code field format is invalid.")
                .MustAsync(IsCodeAvailableAsync)
                .WithMessage("The code has already been taken.")
                .OverridePropertyName("code"));
        OneOf(c => c.Category, "category", AccountingTemplateRules.Categories);
        OneOf(c => c.JournalType, "journal_type", AccountingTemplateRules.JournalTypes);
        OneOf(c => c.LedgerType, "ledger_type", AccountingTemplateRules.LedgerTypes);

        _ = When(c => c.Id is null || c.Names.HasValue, () =>
            RuleFor(c => c.Names.Value)
                .Custom((names, context) => ValidateNames(names, context)));
        _ = When(c => c.Descriptions.Value is not null, () =>
            RuleFor(c => c.Descriptions.Value)
                .Custom((descriptions, context) => ValidateDescriptions(descriptions!, context)));
        _ = When(c => c.Id is null || c.Parameters.HasValue, () =>
            RuleFor(c => c.Parameters.Value)
                .Custom((parameters, context) => ValidateParameters(parameters, context)));
        _ = When(c => c.Id is null || c.Lines.HasValue, () =>
            RuleFor(c => c.Lines.Value)
                .Custom((lines, context) => ValidateLines(lines, context)));
    }

    private static void ValidateNames(IReadOnlyDictionary<string, string?>? names, ValidationContext<SaveAccountingTemplateCommand> context)
    {
        if (names is null || names.Count == 0)
        {
            context.AddFailure("names", "The names field is required.");
            return;
        }

        foreach (var locale in AccountingTemplateRules.NameLocales)
        {
            var key = "names." + locale;
            var value = names.GetValueOrDefault(locale);
            if (string.IsNullOrWhiteSpace(value))
            {
                context.AddFailure(key, $"The {key} field is required when names is present.");
            }
            else if (value.Length > AccountingTemplateRules.NameMaxLength)
            {
                context.AddFailure(key, TooLong(key, AccountingTemplateRules.NameMaxLength));
            }
        }
    }

    private static void ValidateDescriptions(IReadOnlyDictionary<string, string?> descriptions, ValidationContext<SaveAccountingTemplateCommand> context)
    {
        foreach (var (locale, value) in descriptions)
        {
            if (value is { Length: > AccountingTemplateRules.DescriptionMaxLength })
            {
                var key = "descriptions." + locale;
                context.AddFailure(key, TooLong(key, AccountingTemplateRules.DescriptionMaxLength));
            }
        }
    }

    private static void ValidateParameters(IReadOnlyList<AccountingTemplateParameterInput>? parameters, ValidationContext<SaveAccountingTemplateCommand> context)
    {
        if (parameters is null || parameters.Count == 0)
        {
            context.AddFailure("parameters", "The parameters field is required.");
            return;
        }

        for (var index = 0; index < parameters.Count; index++)
        {
            var prefix = "parameters." + index.ToString(CultureInfo.InvariantCulture) + ".";
            var parameter = parameters[index];
            if (string.IsNullOrWhiteSpace(parameter.Key))
            {
                context.AddFailure(prefix + "key", $"The {prefix}key field is required.");
            }
            else if (parameter.Key.Length > AccountingTemplateRules.ParameterKeyMaxLength)
            {
                context.AddFailure(prefix + "key", TooLong(prefix + "key", AccountingTemplateRules.ParameterKeyMaxLength));
            }
            else if (!AccountingTemplateRules.IsParameterKey(parameter.Key))
            {
                context.AddFailure(prefix + "key", $"The {prefix}key field format is invalid.");
            }

            ValidateChoice(parameter.Type, prefix + "type", AccountingTemplateRules.ParameterTypes, context);
        }
    }

    private static void ValidateLines(IReadOnlyList<AccountingTemplateLineInput>? lines, ValidationContext<SaveAccountingTemplateCommand> context)
    {
        if (lines is null || lines.Count == 0)
        {
            context.AddFailure("lines", "The lines field is required.");
            return;
        }

        if (lines.Count < AccountingTemplateRules.MinLines)
        {
            context.AddFailure("lines", $"The lines field must have at least {AccountingTemplateRules.MinLines} items.");
        }

        for (var index = 0; index < lines.Count; index++)
        {
            var prefix = "lines." + index.ToString(CultureInfo.InvariantCulture) + ".";
            var line = lines[index];
            if (string.IsNullOrWhiteSpace(line.Account))
            {
                context.AddFailure(prefix + "account", $"The {prefix}account field is required.");
            }
            else if (line.Account.Length > AccountingTemplateRules.LineAccountMaxLength)
            {
                context.AddFailure(prefix + "account", TooLong(prefix + "account", AccountingTemplateRules.LineAccountMaxLength));
            }

            ValidateChoice(line.Side, prefix + "side", AccountingTemplateRules.Sides, context);
            ValidateChoice(line.Amount, prefix + "amount", AccountingTemplateRules.AmountKinds, context);
            if (line.Description is { Length: > AccountingTemplateRules.NameMaxLength })
            {
                context.AddFailure(prefix + "description", TooLong(prefix + "description", AccountingTemplateRules.NameMaxLength));
            }
        }
    }

    private static void ValidateChoice(string? value, string key, IReadOnlyList<string> allowed, ValidationContext<SaveAccountingTemplateCommand> context)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            context.AddFailure(key, $"The {key} field is required.");
        }
        else if (!allowed.Contains(value, StringComparer.Ordinal))
        {
            context.AddFailure(key, $"The selected {key} is invalid.");
        }
    }

    private static string TooLong(string key, int max) =>
        $"The {key} field must not be greater than {max.ToString(CultureInfo.InvariantCulture)} characters.";

    private void OneOf(Func<SaveAccountingTemplateCommand, Optional<string?>> accessor, string name, IReadOnlyList<string> allowed)
    {
        _ = When(c => accessor(c).Value is not null, () =>
            RuleFor(c => accessor(c).Value)
                .Must(value => allowed.Contains(value, StringComparer.Ordinal))
                .WithMessage($"The selected {name.Replace('_', ' ')} is invalid.")
                .OverridePropertyName(name));
    }

    private async Task<bool> IsCodeAvailableAsync(SaveAccountingTemplateCommand command, string? code, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(code) || _tenant.TenantId is not { } tenantId)
        {
            return true;
        }

        var ignore = command.Id;
        return !await _templates.AnyAsync(t => t.TenantId == tenantId && t.Code == code && t.Id != ignore, cancellationToken).ConfigureAwait(false);
    }
}
