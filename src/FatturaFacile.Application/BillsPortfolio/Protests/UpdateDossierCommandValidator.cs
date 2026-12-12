// <copyright file="UpdateDossierCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.BillsPortfolio;
using FluentValidation;

namespace FatturaFacile.Application.BillsPortfolio.Protests;

/// <summary>The rules of <see cref="UpdateDossierCommand"/> (Laravel "UpdateDossierRequest").</summary>
public sealed class UpdateDossierCommandValidator : AbstractValidator<UpdateDossierCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateDossierCommandValidator"/> class.
    /// </summary>
    public UpdateDossierCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.OneOf(failures, "recovery_status", command.RecoveryStatus, Presence.RequiredWhenSent, RecoveryStatuses.All);
            ContractRules.Text(failures, "notary_name", command.NotaryName, Presence.Optional, 140);
            ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, 2000);
        });
    }
}
