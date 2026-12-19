// <copyright file="GetSignaturePolicyQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ElectronicSignature;
using FluentValidation;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Validates <see cref="GetSignaturePolicyQuery"/>.</summary>
public sealed class GetSignaturePolicyQueryValidator : AbstractValidator<GetSignaturePolicyQuery>
{
    private const decimal MaxAmount = 999_999_999_999m;

    /// <summary>Initializes a new instance of the <see cref="GetSignaturePolicyQueryValidator"/> class.</summary>
    public GetSignaturePolicyQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) =>
        {
            if (string.IsNullOrEmpty(query.DocumentType))
            {
                context.AddFailure("document_type", "The document type field is required.");
            }
            else if (!SignableTypes.All.Contains(query.DocumentType, StringComparer.Ordinal))
            {
                context.AddFailure("document_type", "The selected document type is invalid.");
            }

            if (query.Amount is { } amount && (amount < 0m || amount > MaxAmount))
            {
                context.AddFailure("amount", "The amount field must be between 0 and 999999999999.");
            }
        });
    }
}
