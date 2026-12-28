// <copyright file="PublishIncidentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Observability;

/// <summary>Validates <see cref="PublishIncidentCommand"/>.</summary>
public sealed class PublishIncidentCommandValidator : AbstractValidator<PublishIncidentCommand>
{
    /// <summary>Initializes a new instance of the <see cref="PublishIncidentCommandValidator"/> class.</summary>
    public PublishIncidentCommandValidator()
    {
        _ = RuleFor(c => c.Public).NotNull().OverridePropertyName("public");
        _ = RuleFor(c => c.Title).NotEmpty().When(c => c.Public == true).OverridePropertyName("title");
        _ = RuleFor(c => c.Title).MaximumLength(190).OverridePropertyName("title");
        _ = RuleFor(c => c.Message).MaximumLength(4000).OverridePropertyName("message");
    }
}
