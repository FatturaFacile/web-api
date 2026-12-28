// <copyright file="CalculateTeleworkQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.Telework;

/// <summary>Validates <see cref="CalculateTeleworkQuery"/>.</summary>
public sealed class CalculateTeleworkQueryValidator : TeleworkInputValidator<CalculateTeleworkQuery>
{
    /// <summary>Initializes a new instance of the <see cref="CalculateTeleworkQueryValidator"/> class.</summary>
    public CalculateTeleworkQueryValidator()
        : base(q => q.Input)
    {
    }
}
