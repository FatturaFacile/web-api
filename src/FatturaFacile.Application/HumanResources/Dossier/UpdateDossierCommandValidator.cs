// <copyright file="UpdateDossierCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Dossier;

/// <summary>Validates <see cref="UpdateDossierCommand"/>.</summary>
public sealed class UpdateDossierCommandValidator : AbstractValidator<UpdateDossierCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateDossierCommandValidator"/> class.</summary>
    /// <param name="lookups">The lookups dependency.</param>
    public UpdateDossierCommandValidator(DossierLookups lookups)
    {
        ArgumentNullException.ThrowIfNull(lookups);
        this.Check<UpdateDossierCommand>((command, failures) => DossierValidation.Check(failures, command, Presence.RequiredWhenSent));
        this.CheckLookups<UpdateDossierCommand>(lookups.CheckAsync);
    }
}
