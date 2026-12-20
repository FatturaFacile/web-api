// <copyright file="SendArubaEsitoCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ArubaEInvoicing;
using FluentValidation;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Validates <see cref="SendArubaEsitoCommand"/>.</summary>
public sealed class SendArubaEsitoCommandValidator : AbstractValidator<SendArubaEsitoCommand>
{
    private const int MaxDescription = 255;

    /// <summary>Initializes a new instance of the <see cref="SendArubaEsitoCommandValidator"/> class.</summary>
    public SendArubaEsitoCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (command.Esito is null)
            {
                context.AddFailure("esito", "The esito field is required.");
            }
            else if (!ArubaEsitoCodes.All.Contains(command.Esito, StringComparer.Ordinal))
            {
                context.AddFailure("esito", "The selected esito is invalid.");
            }

            if (command.Description is { Length: > MaxDescription })
            {
                context.AddFailure("description", "The description field must not be greater than 255 characters.");
            }

            if (string.Equals(command.Esito, ArubaEsitoCodes.Refused, StringComparison.Ordinal) && string.IsNullOrWhiteSpace(command.Description))
            {
                context.AddFailure("description", "The description field is required when esito is EC02.");
            }
        });
    }
}
