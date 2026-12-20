// <copyright file="SubmitArubaFinancialCommunicationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.ArubaEInvoicing;
using FluentValidation;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Validates <see cref="SubmitArubaFinancialCommunicationCommand"/>.</summary>
public sealed class SubmitArubaFinancialCommunicationCommandValidator : AbstractValidator<SubmitArubaFinancialCommunicationCommand>
{
    private const int MaxUserId = 190;
    private const int BytesPerKilobyte = 1024;

    /// <summary>Initializes a new instance of the <see cref="SubmitArubaFinancialCommunicationCommandValidator"/> class.</summary>
    /// <param name="options">The settings of the module.</param>
    public SubmitArubaFinancialCommunicationCommandValidator(IOptions<ArubaEInvoicingOptions> options)
    {
        ArgumentNullException.ThrowIfNull(options);
        var maxBytes = options.Value.MaxFileBytes;
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (command.ComunicationType is null)
            {
                context.AddFailure("comunication_type", "The comunication type field is required.");
            }
            else if (!ArubaFinancialCommunicationTypes.All.Contains(command.ComunicationType, StringComparer.Ordinal))
            {
                context.AddFailure("comunication_type", "The selected comunication type is invalid.");
            }

            if (command.Content is null || string.IsNullOrWhiteSpace(command.FileName))
            {
                context.AddFailure("file", "The file field is required.");
            }
            else if (command.Content.Value.Length > maxBytes)
            {
                context.AddFailure("file", string.Create(CultureInfo.InvariantCulture, $"The file field must not be greater than {maxBytes / BytesPerKilobyte} kilobytes."));
            }

            if (command.ArubaUserId is { Length: > MaxUserId })
            {
                context.AddFailure("aruba_user_id", "The aruba user id field must not be greater than 190 characters.");
            }
        });
    }
}
