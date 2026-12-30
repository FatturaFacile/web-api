// <copyright file="PreviewReturnQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.BillsPortfolio.Protests;

/// <summary>
/// Checks the data of a return preview with the rules of the return.
/// </summary>
public sealed class PreviewReturnQueryValidator : AbstractValidator<PreviewReturnQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PreviewReturnQueryValidator"/> class.
    /// </summary>
    /// <param name="operation">The rules of the operation.</param>
    public PreviewReturnQueryValidator(IValidator<RegisterReturnCommand> operation)
    {
        ArgumentNullException.ThrowIfNull(operation);
        _ = RuleFor(query => query.Return).CustomAsync(async (terms, context, cancellationToken) =>
        {
            var result = await operation.ValidateAsync(terms, cancellationToken).ConfigureAwait(false);
            foreach (var failure in result.Errors)
            {
                context.AddFailure(failure);
            }
        });
    }
}
