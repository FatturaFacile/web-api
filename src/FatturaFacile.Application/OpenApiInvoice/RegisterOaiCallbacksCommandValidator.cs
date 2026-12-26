// <copyright file="RegisterOaiCallbacksCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.OpenApiInvoice;
using FluentValidation;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Validates <see cref="RegisterOaiCallbacksCommand"/>.</summary>
public sealed class RegisterOaiCallbacksCommandValidator : AbstractValidator<RegisterOaiCallbacksCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RegisterOaiCallbacksCommandValidator"/> class.</summary>
    public RegisterOaiCallbacksCommandValidator()
    {
        _ = RuleFor(c => c.Events)
            .Must(v => v!.All(e => OaiCountries.Configurable.Any(c => OaiCountries.CallbackEvents(c).Contains(e, StringComparer.Ordinal))))
            .When(c => c.Events is not null)
            .WithMessage("The selected events are invalid.")
            .OverridePropertyName("events");
    }
}
