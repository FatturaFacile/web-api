// <copyright file="RequestArubaDownloadCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.ArubaEInvoicing;
using FluentValidation;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Validates <see cref="RequestArubaDownloadCommand"/>.</summary>
public sealed class RequestArubaDownloadCommandValidator : AbstractValidator<RequestArubaDownloadCommand>
{
    private const int MaxInvoices = 100;

    /// <summary>Initializes a new instance of the <see cref="RequestArubaDownloadCommandValidator"/> class.</summary>
    public RequestArubaDownloadCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (command.Direction is null)
            {
                context.AddFailure("direction", "The direction field is required.");
            }
            else if (!ArubaDirections.All.Contains(command.Direction, StringComparer.Ordinal))
            {
                context.AddFailure("direction", "The selected direction is invalid.");
            }

            if (command.Ids is null || command.Ids.Count == 0)
            {
                context.AddFailure("ids", "The ids field is required.");
            }
            else
            {
                if (command.Ids.Count > MaxInvoices)
                {
                    context.AddFailure("ids", "The ids field must not have more than 100 items.");
                }

                for (var index = 0; index < command.Ids.Count; index++)
                {
                    if (command.Ids[index] is null || command.Ids[index] == Guid.Empty)
                    {
                        context.AddFailure(string.Create(CultureInfo.InvariantCulture, $"ids.{index}"), string.Create(CultureInfo.InvariantCulture, $"The ids.{index} field must be a valid UUID."));
                    }
                }
            }

            if (command.Types is null || command.Types.Count == 0)
            {
                context.AddFailure("types", "The types field is required.");
            }
            else
            {
                for (var index = 0; index < command.Types.Count; index++)
                {
                    if (!ArubaDownloadTypes.All.Contains(command.Types[index], StringComparer.Ordinal))
                    {
                        context.AddFailure(string.Create(CultureInfo.InvariantCulture, $"types.{index}"), string.Create(CultureInfo.InvariantCulture, $"The selected types.{index} is invalid."));
                    }
                }
            }
        });
    }
}
