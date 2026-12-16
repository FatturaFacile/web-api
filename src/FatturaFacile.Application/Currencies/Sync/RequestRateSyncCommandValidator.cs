// <copyright file="RequestRateSyncCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Settings;
using FluentValidation;

namespace FatturaFacile.Application.Currencies.Sync;

/// <summary>Validates the providers of a synchronisation.</summary>
public sealed class RequestRateSyncCommandValidator : AbstractValidator<RequestRateSyncCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RequestRateSyncCommandValidator"/> class.</summary>
    public RequestRateSyncCommandValidator()
    {
        _ = RuleForEach(c => c.Providers)
            .Must(p => p is not null && ExchangeRateProviders.All.Contains(p, StringComparer.Ordinal))
            .WithMessage("The provider must be ecb, snb or estv.")
            .OverridePropertyName("providers");
    }
}
