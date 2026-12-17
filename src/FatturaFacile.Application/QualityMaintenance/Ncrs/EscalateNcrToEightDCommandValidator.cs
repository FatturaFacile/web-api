// <copyright file="EscalateNcrToEightDCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.QualityMaintenance.EightD;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.QualityMaintenance.Ncrs;

/// <summary>Validates <see cref="EscalateNcrToEightDCommand"/>.</summary>
public sealed class EscalateNcrToEightDCommandValidator : AbstractValidator<EscalateNcrToEightDCommand>
{
    /// <summary>Initializes a new instance of the <see cref="EscalateNcrToEightDCommandValidator"/> class.</summary>
    /// <param name="rules">The rules.</param>
    public EscalateNcrToEightDCommandValidator(EightDValidation rules)
    {
        this.Check((command, failures) => EightDValidation.CheckHeader(failures, command, Presence.Optional));
        this.CheckLookups((command, failures, cancellationToken) => rules.CheckMemberAsync(failures, "leader_id", command.LeaderId.Value, cancellationToken));
    }
}
