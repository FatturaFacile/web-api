// <copyright file="LinkQualityEightDNcrCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Quality.EightD;

/// <summary>Validates <see cref="LinkQualityEightDNcrCommand"/>.</summary>
public sealed class LinkQualityEightDNcrCommandValidator : AbstractValidator<LinkQualityEightDNcrCommand>
{
    /// <summary>Initializes a new instance of the <see cref="LinkQualityEightDNcrCommandValidator"/> class.</summary>
    public LinkQualityEightDNcrCommandValidator()
    {
        this.Check((command, failures) => _ = ContractRules.Filled(failures, "ncr_id", command.NcrId, Presence.Required));
    }
}
