// <copyright file="ReceiveInboundEmailCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>Validates <see cref="ReceiveInboundEmailCommand"/>.</summary>
public sealed class ReceiveInboundEmailCommandValidator : AbstractValidator<ReceiveInboundEmailCommand>
{
    private const int MaxAttachments = 20;

    /// <summary>Initializes a new instance of the <see cref="ReceiveInboundEmailCommandValidator"/> class.</summary>
    public ReceiveInboundEmailCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            Text(command.To, "to", 255, required: true, context);
            Text(command.From, "from", 255, required: false, context);
            Text(command.Subject, "subject", 500, required: false, context);
            Text(command.MessageId, "message_id", 255, required: true, context);
            CheckAttachments(command.Attachments, context);
        });
    }

    private static void CheckAttachments(IReadOnlyList<OcrInboundAttachment>? attachments, FluentValidation.ValidationContext<ReceiveInboundEmailCommand> context)
    {
        if (attachments is null || attachments.Count == 0)
        {
            context.AddFailure("attachments", attachments is null ? "The attachments field is required." : "The attachments field must have at least 1 items.");
            return;
        }

        if (attachments.Count > MaxAttachments)
        {
            context.AddFailure("attachments", string.Create(CultureInfo.InvariantCulture, $"The attachments field must not have more than {MaxAttachments} items."));
            return;
        }

        for (var index = 0; index < attachments.Count; index++)
        {
            var prefix = string.Create(CultureInfo.InvariantCulture, $"attachments.{index}.");
            Text(attachments[index].FileName, prefix + "filename", 255, required: true, context);
            Text(attachments[index].ContentType, prefix + "content_type", 100, required: false, context);
            Text(attachments[index].ContentBase64, prefix + "content_base64", int.MaxValue, required: true, context);
        }
    }

    private static void Text(string? value, string field, int limit, bool required, FluentValidation.ValidationContext<ReceiveInboundEmailCommand> context)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            if (required)
            {
                context.AddFailure(field, "The " + field.Replace('_', ' ') + " field is required.");
            }
        }
        else if (value.Length > limit)
        {
            context.AddFailure(field, string.Create(CultureInfo.InvariantCulture, $"The {field.Replace('_', ' ')} field must not be greater than {limit} characters."));
        }
    }
}
