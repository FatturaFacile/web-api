// <copyright file="PostPublicQuoteCommentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Quoting.Portal;

/// <summary>
/// Validates <see cref="PostPublicQuoteCommentCommand"/>.
/// </summary>
public sealed class PostPublicQuoteCommentCommandValidator : AbstractValidator<PostPublicQuoteCommentCommand>
{
    /// <summary>The longest comment.</summary>
    public const int BodyMaxLength = 5000;

    /// <summary>The longest author name.</summary>
    public const int AuthorMaxLength = 190;

    /// <summary>
    /// Initializes a new instance of the <see cref="PostPublicQuoteCommentCommandValidator"/> class.
    /// </summary>
    public PostPublicQuoteCommentCommandValidator()
    {
        _ = RuleFor(c => c.Body)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The body field is required.")
            .MaximumLength(BodyMaxLength)
            .WithMessage("The body field must not be greater than 5000 characters.")
            .OverridePropertyName("body");
        _ = RuleFor(c => c.AuthorName)
            .MaximumLength(AuthorMaxLength)
            .WithMessage("The author name field must not be greater than 190 characters.")
            .OverridePropertyName("author_name");
    }
}
