// <copyright file="DispatchCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.AiOrchestrator;
using FluentValidation;

namespace FatturaFacile.Application.AiOrchestrator.Dispatch;

/// <summary>
/// Validates <see cref="DispatchCommand"/> (the rules of the Laravel "DispatchPromptRequest"). Every failure is reported under the
/// request field, the items of a list under "field.index.name".
/// </summary>
public sealed class DispatchCommandValidator : AbstractValidator<DispatchCommand>
{
    private const int MaxHistory = 50;
    private const int MaxImages = 8;
    private const int MaxTexts = 100;
    private const int MaxEntities = 100;
    private const int EntityValueMaxLength = 200;
    private const decimal MaxTemperature = 2m;
    private const int MaxTokensLimit = 32_000;

    /// <summary>
    /// Initializes a new instance of the <see cref="DispatchCommandValidator"/> class.
    /// </summary>
    public DispatchCommandValidator()
    {
        _ = RuleFor(c => c).Custom(Validate);
    }

    private static string Label(string field) => field.Replace('_', ' ');

    private static string Number(int value) => value.ToString(CultureInfo.InvariantCulture);

    private static void Fail(ValidationContext<DispatchCommand> context, string field, string message) => context.AddFailure(field, message);

    private static void Length(ValidationContext<DispatchCommand> context, string field, string? value, int max)
    {
        if (value is not null && value.Length > max)
        {
            Fail(context, field, $"The {Label(field)} field must not be greater than {Number(max)} characters.");
        }
    }

    private static void Items(ValidationContext<DispatchCommand> context, string field, int? count, int max)
    {
        if (count > max)
        {
            Fail(context, field, $"The {Label(field)} field must not have more than {Number(max)} items.");
        }
    }

    private static void Required(ValidationContext<DispatchCommand> context, string field, string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            Fail(context, field, $"The {Label(field)} field is required.");
        }
    }

    private static void OneOf(ValidationContext<DispatchCommand> context, string field, string? value, IReadOnlyList<string> allowed)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            Fail(context, field, $"The {Label(field)} field is required.");
        }
        else if (!allowed.Contains(value, StringComparer.Ordinal))
        {
            Fail(context, field, $"The selected {Label(field)} is invalid.");
        }
    }

    private static void Validate(DispatchCommand command, ValidationContext<DispatchCommand> context)
    {
        OneOf(context, "task_capability", command.TaskCapability, TaskCapabilities.All);
        Length(context, "prompt", command.Prompt, DispatchCommand.PromptMaxLength);
        Length(context, "system", command.System, DispatchCommand.SystemMaxLength);
        ValidateHistory(command, context);
        ValidateImages(command, context);
        ValidateTexts(command, context);
        if (command.Temperature is < 0m)
        {
            Fail(context, "temperature", "The temperature field must be at least 0.");
        }

        if (command.Temperature > MaxTemperature)
        {
            Fail(context, "temperature", "The temperature field must not be greater than 2.");
        }

        if (command.MaxOutputTokens is < 1)
        {
            Fail(context, "max_output_tokens", "The max output tokens field must be at least 1.");
        }

        if (command.MaxOutputTokens > MaxTokensLimit)
        {
            Fail(context, "max_output_tokens", "The max output tokens field must not be greater than 32000.");
        }

        ValidateEntities(command, context);
    }

    private static void ValidateHistory(DispatchCommand command, ValidationContext<DispatchCommand> context)
    {
        Items(context, "history", command.History?.Count, MaxHistory);
        for (var index = 0; index < (command.History?.Count ?? 0); index++)
        {
            var turn = command.History![index];
            var path = "history." + Number(index);
            OneOf(context, path + ".role", turn.Role, DispatchCommand.Roles);
            Required(context, path + ".content", turn.Content);
            Length(context, path + ".content", turn.Content, DispatchCommand.PromptMaxLength);
        }
    }

    private static void ValidateImages(DispatchCommand command, ValidationContext<DispatchCommand> context)
    {
        Items(context, "images", command.Images?.Count, MaxImages);
        for (var index = 0; index < (command.Images?.Count ?? 0); index++)
        {
            var image = command.Images![index];
            var path = "images." + Number(index);
            OneOf(context, path + ".mime_type", image.MimeType, DispatchCommand.MimeTypes);
            Required(context, path + ".base64", image.Base64);
            Length(context, path + ".base64", image.Base64, DispatchCommand.ImageMaxLength);
        }
    }

    private static void ValidateTexts(DispatchCommand command, ValidationContext<DispatchCommand> context)
    {
        Items(context, "texts", command.Texts?.Count, MaxTexts);
        for (var index = 0; index < (command.Texts?.Count ?? 0); index++)
        {
            Length(context, "texts." + Number(index), command.Texts![index], DispatchCommand.TextMaxLength);
        }
    }

    private static void ValidateEntities(DispatchCommand command, ValidationContext<DispatchCommand> context)
    {
        Items(context, "entities", command.Entities?.Count, MaxEntities);
        for (var index = 0; index < (command.Entities?.Count ?? 0); index++)
        {
            var entity = command.Entities![index];
            var path = "entities." + Number(index);
            OneOf(context, path + ".type", entity.Type, DispatchCommand.EntityTypes);
            Required(context, path + ".value", entity.Value);
            Length(context, path + ".value", entity.Value, EntityValueMaxLength);
        }
    }
}
