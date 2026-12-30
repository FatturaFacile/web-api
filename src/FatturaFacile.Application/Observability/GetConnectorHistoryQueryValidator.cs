// <copyright file="GetConnectorHistoryQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Observability;

/// <summary>Validates <see cref="GetConnectorHistoryQuery"/>.</summary>
public sealed class GetConnectorHistoryQueryValidator : AbstractValidator<GetConnectorHistoryQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetConnectorHistoryQueryValidator"/> class.</summary>
    public GetConnectorHistoryQueryValidator()
    {
        _ = RuleFor(r => r.Window).SetValidator(new ProfilerWindowValidator()).OverridePropertyName(string.Empty);
    }
}
