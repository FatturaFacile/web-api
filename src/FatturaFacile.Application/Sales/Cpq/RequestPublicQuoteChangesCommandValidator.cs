// <copyright file="RequestPublicQuoteChangesCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// Validates <see cref="RequestPublicQuoteChangesCommand"/> (Laravel "RequestQuoteChangesRequest").
/// </summary>
public sealed class RequestPublicQuoteChangesCommandValidator : AbstractValidator<RequestPublicQuoteChangesCommand>
{
    /// <summary>
    /// The maximum length of the message.
    /// </summary>
    public const int MessageMaxLength = 2000;

    /// <summary>
    /// Initializes a new instance of the <see cref="RequestPublicQuoteChangesCommandValidator"/> class.
    /// </summary>
    public RequestPublicQuoteChangesCommandValidator()
    {
        _ = RuleFor(c => c.Message)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The message field is required.")
            .MaximumLength(MessageMaxLength)
            .WithMessage("The message field must not be greater than 2000 characters.")
            .OverridePropertyName("message");
    }
}
