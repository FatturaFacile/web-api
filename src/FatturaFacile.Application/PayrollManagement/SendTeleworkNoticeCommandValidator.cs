// <copyright file="SendTeleworkNoticeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Validates <see cref="SendTeleworkNoticeCommand"/>.</summary>
public sealed class SendTeleworkNoticeCommandValidator : AbstractValidator<SendTeleworkNoticeCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SendTeleworkNoticeCommandValidator"/> class.</summary>
    public SendTeleworkNoticeCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (command.Year.Value is not { } year)
            {
                context.AddFailure("year", "The year field is required.");
            }
            else if (year is < FrontierFilter.MinimumYear or > FrontierFilter.MaximumYear)
            {
                context.AddFailure("year", string.Create(CultureInfo.InvariantCulture, $"The year field must be between {FrontierFilter.MinimumYear} and {FrontierFilter.MaximumYear}."));
            }

            if (command.Message.Value is { Length: > SendTeleworkNoticeCommand.MaximumMessageLength })
            {
                context.AddFailure("message", string.Create(CultureInfo.InvariantCulture, $"The message field must not be greater than {SendTeleworkNoticeCommand.MaximumMessageLength} characters."));
            }
        });
    }
}
