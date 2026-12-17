// <copyright file="CreateDossierCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Dossier;

/// <summary>Validates <see cref="CreateDossierCommand"/>.</summary>
public sealed class CreateDossierCommandValidator : AbstractValidator<CreateDossierCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateDossierCommandValidator"/> class.</summary>
    /// <param name="lookups">The lookups dependency.</param>
    public CreateDossierCommandValidator(DossierLookups lookups)
    {
        ArgumentNullException.ThrowIfNull(lookups);
        this.Check<CreateDossierCommand>((command, failures) => DossierValidation.Check(failures, command, Presence.Required));
        this.CheckLookups<CreateDossierCommand>(lookups.CheckAsync);
    }
}
