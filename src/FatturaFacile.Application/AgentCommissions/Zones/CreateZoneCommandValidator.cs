// <copyright file="CreateZoneCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AgentCommissions.Zones;

/// <summary>
/// Validates a new zone.
/// </summary>
public sealed class CreateZoneCommandValidator : ZoneFieldsValidator<CreateZoneCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateZoneCommandValidator"/> class.
    /// </summary>
    public CreateZoneCommandValidator()
        : base(isCreate: true)
    {
    }
}
