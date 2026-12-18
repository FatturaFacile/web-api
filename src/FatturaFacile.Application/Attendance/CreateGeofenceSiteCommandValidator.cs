// <copyright file="CreateGeofenceSiteCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Attendance;

/// <summary>Validates <see cref="CreateGeofenceSiteCommand"/>.</summary>
public sealed class CreateGeofenceSiteCommandValidator : AbstractValidator<CreateGeofenceSiteCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateGeofenceSiteCommandValidator"/> class.</summary>
    public CreateGeofenceSiteCommandValidator()
    {
        this.Check<CreateGeofenceSiteCommand>((command, failures) => GeofenceSiteRules.Check(failures, command.Fields, Presence.Required));
    }
}
