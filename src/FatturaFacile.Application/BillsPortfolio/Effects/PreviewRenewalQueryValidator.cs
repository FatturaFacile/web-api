// <copyright file="PreviewRenewalQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.BillsPortfolio.Effects;

/// <summary>
/// Checks the terms of a renewal preview with the rules of the renewal.
/// </summary>
public sealed class PreviewRenewalQueryValidator : AbstractValidator<PreviewRenewalQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PreviewRenewalQueryValidator"/> class.
    /// </summary>
    /// <param name="operation">The rules of the operation.</param>
    public PreviewRenewalQueryValidator(IValidator<RenewEffectCommand> operation)
    {
        ArgumentNullException.ThrowIfNull(operation);
        _ = RuleFor(query => query.Terms).CustomAsync(async (terms, context, cancellationToken) =>
        {
            var result = await operation.ValidateAsync(terms, cancellationToken).ConfigureAwait(false);
            foreach (var failure in result.Errors)
            {
                context.AddFailure(failure);
            }
        });
    }
}
