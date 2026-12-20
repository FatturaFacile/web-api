// <copyright file="PreflightArubaUploadQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Validates <see cref="PreflightArubaUploadQuery"/>.</summary>
public sealed class PreflightArubaUploadQueryValidator : AbstractValidator<PreflightArubaUploadQuery>
{
    /// <summary>Initializes a new instance of the <see cref="PreflightArubaUploadQueryValidator"/> class.</summary>
    /// <param name="options">The settings of the module.</param>
    public PreflightArubaUploadQueryValidator(IOptions<ArubaEInvoicingOptions> options)
    {
        ArgumentNullException.ThrowIfNull(options);
        var maxBytes = options.Value.MaxFileBytes;
        _ = RuleFor(c => c).Custom((query, context) => ArubaUploadFileRules.Check(context, query.FileName, query.Content, query.SenderVat, maxBytes));
    }
}
