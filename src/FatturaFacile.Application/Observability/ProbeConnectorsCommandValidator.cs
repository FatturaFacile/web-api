// <copyright file="ProbeConnectorsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Observability;

/// <summary>Validates <see cref="ProbeConnectorsCommand"/>.</summary>
public sealed class ProbeConnectorsCommandValidator : AbstractValidator<ProbeConnectorsCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ProbeConnectorsCommandValidator"/> class.</summary>
    /// <param name="catalog">The catalog.</param>
    public ProbeConnectorsCommandValidator(ConnectorCatalog catalog)
    {
        _ = RuleFor(c => c.Key).Must(k => string.IsNullOrEmpty(k) || catalog.Find(k) is not null).WithMessage("The connector does not exist.").OverridePropertyName("key");
    }
}
