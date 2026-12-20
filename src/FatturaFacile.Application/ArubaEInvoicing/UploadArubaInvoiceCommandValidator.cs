// <copyright file="UploadArubaInvoiceCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Validates <see cref="UploadArubaInvoiceCommand"/>.</summary>
public sealed class UploadArubaInvoiceCommandValidator : AbstractValidator<UploadArubaInvoiceCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UploadArubaInvoiceCommandValidator"/> class.</summary>
    /// <param name="options">The settings of the module.</param>
    public UploadArubaInvoiceCommandValidator(IOptions<ArubaEInvoicingOptions> options)
    {
        ArgumentNullException.ThrowIfNull(options);
        var maxBytes = options.Value.MaxFileBytes;
        _ = RuleFor(c => c).Custom((command, context) => ArubaUploadFileRules.Check(context, command.FileName, command.Content, command.SenderVat, maxBytes));
    }
}
