// <copyright file="PreviewSignableDocumentQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ElectronicSignature;
using FatturaFacile.Domain.ValueObjects;
using FluentValidation;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Validates <see cref="PreviewSignableDocumentQuery"/>.</summary>
public sealed class PreviewSignableDocumentQueryValidator : AbstractValidator<PreviewSignableDocumentQuery>
{
    /// <summary>Initializes a new instance of the <see cref="PreviewSignableDocumentQueryValidator"/> class.</summary>
    public PreviewSignableDocumentQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) =>
        {
            if (string.IsNullOrEmpty(query.SignableType))
            {
                context.AddFailure("signable_type", "The signable type field is required.");
            }
            else if (!SignableTypes.All.Contains(query.SignableType, StringComparer.Ordinal) || string.Equals(query.SignableType, SignableTypes.Upload, StringComparison.Ordinal))
            {
                context.AddFailure("signable_type", "The selected signable type is invalid.");
            }

            if (query.SignableId is null)
            {
                context.AddFailure("signable_id", "The signable id field is required.");
            }

            if (query.Locale is { } locale && LocaleCode.ResolveBestMatch(locale) is null)
            {
                context.AddFailure("locale", "The selected locale is invalid.");
            }
        });
    }
}
