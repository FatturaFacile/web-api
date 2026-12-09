// <copyright file="UpdateZoneCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AgentCommissions.Zones;

/// <summary>
/// Validates the change of a zone.
/// </summary>
public sealed class UpdateZoneCommandValidator : ZoneFieldsValidator<UpdateZoneCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateZoneCommandValidator"/> class.
    /// </summary>
    public UpdateZoneCommandValidator()
        : base(isCreate: false)
    {
    }
}
