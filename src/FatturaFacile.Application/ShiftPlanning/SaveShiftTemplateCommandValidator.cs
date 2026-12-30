// <copyright file="SaveShiftTemplateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Buffers;
using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>Validates <see cref="SaveShiftTemplateCommand"/>.</summary>
public sealed class SaveShiftTemplateCommandValidator : AbstractValidator<SaveShiftTemplateCommand>
{
    private const int MaxCode = 32;
    private const int MaxName = 120;
    private const int MaxBreak = 240;
    private const int HexLength = 7;

    private static readonly SearchValues<char> HexDigits = SearchValues.Create("0123456789abcdefABCDEF");

    /// <summary>Initializes a new instance of the <see cref="SaveShiftTemplateCommandValidator"/> class.</summary>
    public SaveShiftTemplateCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            ValidateCode(command.Code, context);
            ValidateName(command.Name, context);
            var start = ValidateTime(command.StartTime, "start_time", context);
            var end = ValidateTime(command.EndTime, "end_time", context);
            if (start is not null && start == end)
            {
                context.AddFailure("end_time", "The end time field and start time must be different.");
            }

            if (command.BreakMinutes is { } minutes && minutes is < 0 or > MaxBreak)
            {
                context.AddFailure("break_minutes", minutes < 0 ? "The break minutes field must be at least 0." : "The break minutes field must not be greater than 240.");
            }

            if (command.ColorHex is { Length: > 0 } color && !IsColor(color))
            {
                context.AddFailure("color_hex", "The color hex field format is invalid.");
            }
        });
    }

    /// <summary>Gets the languages every template is named in.</summary>
    public static IReadOnlyList<string> Languages { get; } = ["it", "de", "fr", "en"];

    /// <summary>Parses a local time of the format HH:mm.</summary>
    /// <param name="value">The text.</param>
    /// <param name="time">The time.</param>
    /// <returns>True when the text is a valid time.</returns>
    public static bool TryParseTime(string? value, out TimeOnly time)
    {
        // The parser may read "24:00" as the midnight that follows; a shift time ends at 23:59
        if (value is ['2', '4', ..])
        {
            time = default;
            return false;
        }

        return TimeOnly.TryParseExact(value, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out time);
    }

    private static bool IsColor(string value) =>
        value.Length == HexLength && value[0] == '#' && value.AsSpan(1).IndexOfAnyExcept(HexDigits) < 0;

    private static void ValidateCode(string? code, ValidationContext<SaveShiftTemplateCommand> context)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            context.AddFailure("code", "The code field is required.");
        }
        else if (code.Length > MaxCode)
        {
            context.AddFailure("code", "The code field must not be greater than 32 characters.");
        }
    }

    private static void ValidateName(IReadOnlyDictionary<string, string?>? name, ValidationContext<SaveShiftTemplateCommand> context)
    {
        if (name is null)
        {
            context.AddFailure("name", "The name field is required.");
            return;
        }

        foreach (var language in Languages)
        {
            var value = name.GetValueOrDefault(language);
            if (string.IsNullOrWhiteSpace(value))
            {
                context.AddFailure("name." + language, "The name." + language + " field is required.");
            }
            else if (value.Length > MaxName)
            {
                context.AddFailure("name." + language, "The name." + language + " field must not be greater than 120 characters.");
            }
        }
    }

    private static TimeOnly? ValidateTime(string? value, string field, ValidationContext<SaveShiftTemplateCommand> context)
    {
        var label = field.Replace('_', ' ');
        if (string.IsNullOrWhiteSpace(value))
        {
            context.AddFailure(field, "The " + label + " field is required.");
            return null;
        }

        if (TryParseTime(value, out var time))
        {
            return time;
        }

        context.AddFailure(field, "The " + label + " field must match the format H:i.");
        return null;
    }
}
