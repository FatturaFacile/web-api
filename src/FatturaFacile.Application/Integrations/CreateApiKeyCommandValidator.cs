// <copyright file="CreateApiKeyCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.Integrations;

/// <summary>Validates <see cref="CreateApiKeyCommand"/>: the scopes must be known and held by the caller.</summary>
public sealed class CreateApiKeyCommandValidator : AbstractValidator<CreateApiKeyCommand>
{
    private const int NameMaxLength = 100;
    private const int MaxScopes = 20;

    /// <summary>Initializes a new instance of the <see cref="CreateApiKeyCommandValidator"/> class.</summary>
    /// <param name="scopes">The scope guard.</param>
    /// <param name="time">The clock.</param>
    public CreateApiKeyCommandValidator(ApiKeyScopeGuard scopes, TimeProvider time)
    {
        _ = RuleFor(c => c.Name).NotEmpty().WithMessage("The name field is required.")
            .MaximumLength(NameMaxLength).WithMessage("The name field must not be greater than 100 characters.")
            .OverridePropertyName("name");
        _ = RuleFor(c => c.Scopes)
            .Must(list => list is { Count: > 0 and <= MaxScopes }).WithMessage("The scopes field must have between 1 and 20 items.")
            .OverridePropertyName("scopes");
        _ = RuleFor(c => c.Scopes).CustomAsync(async (list, context, cancellationToken) =>
        {
            if (list is not { Count: > 0 and <= MaxScopes })
            {
                return;
            }

            for (var index = 0; index < list.Count; index++)
            {
                if (!await scopes.HoldsAsync(list[index], cancellationToken).ConfigureAwait(false))
                {
                    var field = string.Create(CultureInfo.InvariantCulture, $"scopes.{index}");
                    context.AddFailure(field, $"The selected {field} is invalid.");
                }
            }
        });
        _ = RuleFor(c => c.ExpiresAt)
            .Must(expires => expires is null || expires > time.GetUtcNow()).WithMessage("The expires at field must be a date after now.")
            .OverridePropertyName("expires_at");
    }
}
