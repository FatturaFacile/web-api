// <copyright file="UpdateEightDReportCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.QualityMaintenance.EightD;

/// <summary>Validates <see cref="UpdateEightDReportCommand"/>.</summary>
public sealed class UpdateEightDReportCommandValidator : AbstractValidator<UpdateEightDReportCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateEightDReportCommandValidator"/> class.</summary>
    /// <param name="rules">The rules.</param>
    public UpdateEightDReportCommandValidator(EightDValidation rules)
    {
        this.Check((command, failures) =>
        {
            EightDValidation.CheckHeader(failures, command, Presence.RequiredWhenSent);
            if (command.Origin.HasValue)
            {
                ContractRules.Add(failures, "origin", "The origin field is prohibited.");
            }

            if (command.NcrIds.Value is { Count: > EightDValidation.MaxNcrs })
            {
                ContractRules.Add(failures, "ncr_ids", "The ncr ids field must not have more than 50 items.");
            }
        });
        this.CheckLookups((command, failures, cancellationToken) => rules.CheckMemberAsync(failures, "leader_id", command.LeaderId.Value, cancellationToken));
    }
}
