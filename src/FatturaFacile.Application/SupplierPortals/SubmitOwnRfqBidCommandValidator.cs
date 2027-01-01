// <copyright file="SubmitOwnRfqBidCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Rfqs;
using FluentValidation;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Validates the bid inside <see cref="SubmitOwnRfqBidCommand"/> with the rules of the invitation link.</summary>
public sealed class SubmitOwnRfqBidCommandValidator : AbstractValidator<SubmitOwnRfqBidCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SubmitOwnRfqBidCommandValidator"/> class.</summary>
    public SubmitOwnRfqBidCommandValidator()
    {
        var bidRules = new SubmitRfqBidCommandValidator();
        _ = RuleFor(c => c).CustomAsync(async (command, context, cancellationToken) =>
        {
            var result = await bidRules.ValidateAsync(command.Bid, cancellationToken).ConfigureAwait(false);
            foreach (var failure in result.Errors)
            {
                context.AddFailure(failure.PropertyName, failure.ErrorMessage);
            }
        });
    }
}
