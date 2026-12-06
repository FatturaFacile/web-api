// <copyright file="CreateStatementSchemeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Ledger;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.StatementSchemes;

/// <summary>
/// Validates <see cref="CreateStatementSchemeCommand"/> with the rules of Laravel "StoreStatementSchemeRequest", including the check
/// that a subtotal only uses rows above it.
/// </summary>
public sealed class CreateStatementSchemeCommandValidator : AbstractValidator<CreateStatementSchemeCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateStatementSchemeCommandValidator"/> class.
    /// </summary>
    public CreateStatementSchemeCommandValidator()
    {
        _ = RuleFor(c => c.Name.Value)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The name field is required.")
            .MaximumLength(StatementSchemeRules.NameMaxLength)
            .WithMessage(TooLong("name", StatementSchemeRules.NameMaxLength))
            .OverridePropertyName("name");
        _ = RuleFor(c => c.StatementType.Value)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The statement type field is required.")
            .Must(type => StatementSchemeRules.StatementTypes.Contains(type, StringComparer.Ordinal))
            .WithMessage("The selected statement type is invalid.")
            .OverridePropertyName("statement_type");
        _ = When(c => c.Description.Value is { Length: > StatementSchemeRules.DescriptionMaxLength }, () =>
            RuleFor(c => c.Description.Value)
                .Must(_ => false)
                .WithMessage(TooLong("description", StatementSchemeRules.DescriptionMaxLength))
                .OverridePropertyName("description"));
        _ = RuleFor(c => c.Rows.Value)
            .Custom((rows, context) => ValidateRows(rows, context));
    }

    private static string TooLong(string key, int max) =>
        $"The {key.Replace('_', ' ')} field must not be greater than {max.ToString(CultureInfo.InvariantCulture)} characters.";

    private static string Key(int index, string field) =>
        "rows." + index.ToString(CultureInfo.InvariantCulture) + "." + field;

    private static void ValidateRows(IReadOnlyList<StatementSchemeRowInput>? rows, ValidationContext<CreateStatementSchemeCommand> context)
    {
        if (rows is null || rows.Count == 0)
        {
            context.AddFailure("rows", "The rows field is required.");
            return;
        }

        if (rows.Count > StatementSchemeRules.MaxRows)
        {
            context.AddFailure("rows", $"The rows field must not have more than {StatementSchemeRules.MaxRows.ToString(CultureInfo.InvariantCulture)} items.");
        }

        var duplicated = rows
            .Select(r => r.Code)
            .OfType<string>()
            .Where(code => !string.IsNullOrWhiteSpace(code))
            .GroupBy(code => code, StringComparer.Ordinal)
            .Where(group => group.Skip(1).Any())
            .Select(group => group.Key)
            .ToHashSet(StringComparer.Ordinal);
        var seen = new List<string?>();
        for (var index = 0; index < rows.Count; index++)
        {
            var row = rows[index];
            ValidateRow(row, index, duplicated, context);
            ValidateFormulaOrder(row, index, seen, context);
            seen.Add(row.Code);
        }
    }

    private static void ValidateRow(StatementSchemeRowInput row, int index, HashSet<string> duplicated, ValidationContext<CreateStatementSchemeCommand> context)
    {
        if (string.IsNullOrWhiteSpace(row.Code))
        {
            context.AddFailure(Key(index, "code"), $"The {Key(index, "code")} field is required.");
        }
        else if (row.Code.Length > StatementSchemeRules.RowCodeMaxLength)
        {
            context.AddFailure(Key(index, "code"), TooLong(Key(index, "code"), StatementSchemeRules.RowCodeMaxLength));
        }
        else if (duplicated.Contains(row.Code))
        {
            context.AddFailure(Key(index, "code"), $"The {Key(index, "code")} field has a duplicate value.");
        }

        if (string.IsNullOrWhiteSpace(row.Label))
        {
            context.AddFailure(Key(index, "label"), $"The {Key(index, "label")} field is required.");
        }
        else if (row.Label.Length > StatementSchemeRules.LabelMaxLength)
        {
            context.AddFailure(Key(index, "label"), TooLong(Key(index, "label"), StatementSchemeRules.LabelMaxLength));
        }

        if (string.IsNullOrWhiteSpace(row.RowType))
        {
            context.AddFailure(Key(index, "row_type"), $"The {Key(index, "row_type")} field is required.");
        }
        else if (!StatementSchemeRules.RowTypes.Contains(row.RowType, StringComparer.Ordinal))
        {
            context.AddFailure(Key(index, "row_type"), $"The selected {Key(index, "row_type")} is invalid.");
        }

        ValidateSign(row.Sign, Key(index, "sign"), context);
        ValidatePrefixes(row, index, context);
        ValidateFormula(row, index, context);
    }

    private static void ValidateSign(int? sign, string key, ValidationContext<CreateStatementSchemeCommand> context)
    {
        if (sign is { } value && !StatementSchemeRules.IsSign(value))
        {
            context.AddFailure(key, $"The selected {key} is invalid.");
        }
    }

    private static void ValidatePrefixes(StatementSchemeRowInput row, int index, ValidationContext<CreateStatementSchemeCommand> context)
    {
        var key = Key(index, "account_prefixes");
        if (string.Equals(row.RowType, StatementSchemeRules.Accounts, StringComparison.Ordinal) && (row.AccountPrefixes is null || row.AccountPrefixes.Count == 0))
        {
            context.AddFailure(key, $"The {key} field is required when {Key(index, "row_type")} is accounts.");
        }

        for (var item = 0; item < (row.AccountPrefixes?.Count ?? 0); item++)
        {
            if (row.AccountPrefixes![item].Length > StatementSchemeRules.PrefixMaxLength)
            {
                var itemKey = key + "." + item.ToString(CultureInfo.InvariantCulture);
                context.AddFailure(itemKey, TooLong(itemKey, StatementSchemeRules.PrefixMaxLength));
            }
        }
    }

    private static void ValidateFormula(StatementSchemeRowInput row, int index, ValidationContext<CreateStatementSchemeCommand> context)
    {
        var key = Key(index, "formula");
        if (string.Equals(row.RowType, StatementSchemeRules.Subtotal, StringComparison.Ordinal) && (row.Formula is null || row.Formula.Count == 0))
        {
            context.AddFailure(key, $"The {key} field is required when {Key(index, "row_type")} is subtotal.");
        }

        for (var item = 0; item < (row.Formula?.Count ?? 0); item++)
        {
            var operand = row.Formula![item];
            var rowKey = key + "." + item.ToString(CultureInfo.InvariantCulture) + ".row";
            if (string.IsNullOrWhiteSpace(operand.Row))
            {
                context.AddFailure(rowKey, $"The {rowKey} field is required.");
            }
            else if (operand.Row.Length > StatementSchemeRules.RowCodeMaxLength)
            {
                context.AddFailure(rowKey, TooLong(rowKey, StatementSchemeRules.RowCodeMaxLength));
            }

            ValidateSign(operand.Sign, key + "." + item.ToString(CultureInfo.InvariantCulture) + ".sign", context);
        }
    }

    private static void ValidateFormulaOrder(StatementSchemeRowInput row, int index, List<string?> seen, ValidationContext<CreateStatementSchemeCommand> context)
    {
        foreach (var operand in row.Formula ?? [])
        {
            if (!seen.Contains(operand.Row, StringComparer.Ordinal))
            {
                context.AddFailure(Key(index, "formula"), "A subtotal can only use rows above it.");
            }
        }
    }
}
