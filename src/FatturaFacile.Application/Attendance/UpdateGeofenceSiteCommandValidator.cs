// <copyright file="UpdateGeofenceSiteCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Attendance;

/// <summary>Validates <see cref="UpdateGeofenceSiteCommand"/>.</summary>
public sealed class UpdateGeofenceSiteCommandValidator : AbstractValidator<UpdateGeofenceSiteCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateGeofenceSiteCommandValidator"/> class.</summary>
    public UpdateGeofenceSiteCommandValidator()
    {
        this.Check<UpdateGeofenceSiteCommand>((command, failures) => GeofenceSiteRules.Check(failures, command.Fields, Presence.RequiredWhenSent));
    }
}
