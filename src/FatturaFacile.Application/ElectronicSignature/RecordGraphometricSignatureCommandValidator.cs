// <copyright file="RecordGraphometricSignatureCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.RegularExpressions;
using FluentValidation;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Validates <see cref="RecordGraphometricSignatureCommand"/>.</summary>
public sealed partial class RecordGraphometricSignatureCommandValidator : AbstractValidator<RecordGraphometricSignatureCommand>
{
    private const int MinPoints = 8;
    private const int MaxPoints = 20000;
    private const int MaxImage = 700_000;

    /// <summary>Initializes a new instance of the <see cref="RecordGraphometricSignatureCommandValidator"/> class.</summary>
    public RecordGraphometricSignatureCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            CheckStrokes(command.Strokes, context);
            CheckCanvas(command.Canvas, context);
            if (command.Device?.Name is { Length: > 120 })
            {
                context.AddFailure("device.name", "The device name field must not be greater than 120 characters.");
            }

            if (command.Image is { } image && (image.Length > MaxImage || !ImagePattern.IsMatch(image)))
            {
                context.AddFailure("image", "The image field format is invalid.");
            }

            if (command.ConsentTerms != true)
            {
                context.AddFailure("consent_terms", "The consent terms field must be accepted.");
            }

            if (command.ConsentLegal != true)
            {
                context.AddFailure("consent_legal", "The consent legal field must be accepted.");
            }

            Limit(context, command.Identity, "id_document_type", 40);
            Limit(context, command.Identity, "id_document_number", 60);
            Limit(context, command.Identity, "fiscal_code", 32);
        });
    }

    [GeneratedRegex("^data:image/png;base64,[A-Za-z0-9+/=]+$", RegexOptions.None, matchTimeoutMilliseconds: 500)]
    private static partial Regex ImagePattern { get; }

    private static void CheckStrokes(IReadOnlyList<GraphometricPoint>? strokes, ValidationContext<RecordGraphometricSignatureCommand> context)
    {
        if (strokes is null)
        {
            context.AddFailure("strokes", "The strokes field is required.");
            return;
        }

        if (strokes.Count < MinPoints)
        {
            context.AddFailure("strokes", "The strokes field must have at least 8 items.");
        }

        if (strokes.Count > MaxPoints)
        {
            context.AddFailure("strokes", "The strokes field must not have more than 20000 items.");
            return;
        }

        for (var index = 0; index < strokes.Count; index++)
        {
            var path = string.Create(CultureInfo.InvariantCulture, $"strokes.{index}");
            var point = strokes[index];
            Range(context, path + ".x", point.X, 0, 10000, required: true);
            Range(context, path + ".y", point.Y, 0, 10000, required: true);
            Range(context, path + ".pressure", point.Pressure, 0, 1, required: true);
            Range(context, path + ".t", point.T, 0, 600000, required: true);
            Range(context, path + ".stroke", point.Stroke, 0, 500, required: false);
            Range(context, path + ".tilt_x", point.TiltX, -90, 90, required: false);
            Range(context, path + ".tilt_y", point.TiltY, -90, 90, required: false);
        }
    }

    private static void CheckCanvas(GraphometricCanvas? canvas, ValidationContext<RecordGraphometricSignatureCommand> context)
    {
        if (canvas is null)
        {
            context.AddFailure("canvas", "The canvas field is required.");
            return;
        }

        Range(context, "canvas.width", canvas.Width, 100, 4000, required: true);
        Range(context, "canvas.height", canvas.Height, 40, 2000, required: true);
    }

    private static void Range(ValidationContext<RecordGraphometricSignatureCommand> context, string key, double? value, double min, double max, bool required)
    {
        var name = key[(key.LastIndexOf('.', StringComparison.Ordinal) + 1)..].Replace('_', ' ');
        if (value is not { } number)
        {
            if (required)
            {
                context.AddFailure(key, $"The {name} field is required.");
            }
        }
        else if (number < min || number > max)
        {
            context.AddFailure(key, string.Create(CultureInfo.InvariantCulture, $"The {name} field must be between {min} and {max}."));
        }
    }

    private static void Limit(ValidationContext<RecordGraphometricSignatureCommand> context, IReadOnlyDictionary<string, string?>? values, string key, int max)
    {
        if (values is not null && values.TryGetValue(key, out var value) && value is { } text && text.Length > max)
        {
            context.AddFailure("identity." + key, string.Create(CultureInfo.InvariantCulture, $"The identity {key.Replace('_', ' ')} field must not be greater than {max} characters."));
        }
    }
}
