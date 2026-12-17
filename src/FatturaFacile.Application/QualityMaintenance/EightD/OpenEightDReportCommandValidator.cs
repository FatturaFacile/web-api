// <copyright file="OpenEightDReportCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.QualityMaintenance;
using FluentValidation;

namespace FatturaFacile.Application.QualityMaintenance.EightD;

/// <summary>Validates <see cref="OpenEightDReportCommand"/>.</summary>
public sealed class OpenEightDReportCommandValidator : AbstractValidator<OpenEightDReportCommand>
{
    /// <summary>Initializes a new instance of the <see cref="OpenEightDReportCommandValidator"/> class.</summary>
    /// <param name="rules">The rules.</param>
    public OpenEightDReportCommandValidator(EightDValidation rules)
    {
        this.Check((command, failures) =>
        {
            var standalone = command.Origin.Value is { } origin ? !string.Equals(origin, "ncr", StringComparison.Ordinal) : command.NcrIds.Value is not { Count: > 0 };
            EightDValidation.CheckHeader(failures, command, standalone ? Presence.Required : Presence.RequiredWhenSent);
            ContractRules.OneOf(failures, "origin", command.Origin, Presence.Optional, QmcVocabulary.EightDOrigins);
            if (command.NcrIds.Value is { Count: > EightDValidation.MaxNcrs })
            {
                ContractRules.Add(failures, "ncr_ids", "The ncr ids field must not have more than 50 items.");
            }
        });
        this.CheckLookups((command, failures, cancellationToken) => rules.CheckMemberAsync(failures, "leader_id", command.LeaderId.Value, cancellationToken));
    }
}
