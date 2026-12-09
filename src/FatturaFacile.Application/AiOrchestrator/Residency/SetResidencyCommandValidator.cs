// <copyright file="SetResidencyCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm;
using FatturaFacile.Domain.AiOrchestrator;

namespace FatturaFacile.Application.AiOrchestrator.Residency;

/// <summary>
/// Validates <see cref="SetResidencyCommand"/>.
/// </summary>
public sealed class SetResidencyCommandValidator : OptionalFieldValidator<SetResidencyCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SetResidencyCommandValidator"/> class.
    /// </summary>
    public SetResidencyCommandValidator()
    {
        RequiredChoice(c => c.DataResidencyMode, "data_residency_mode", DataResidencyModes.All, _ => true);
    }
}
