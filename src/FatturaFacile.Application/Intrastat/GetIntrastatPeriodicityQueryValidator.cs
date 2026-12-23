// <copyright file="GetIntrastatPeriodicityQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Intrastat;
using FluentValidation;

namespace FatturaFacile.Application.Intrastat;

/// <summary>Validates <see cref="GetIntrastatPeriodicityQuery"/>.</summary>
public sealed class GetIntrastatPeriodicityQueryValidator : AbstractValidator<GetIntrastatPeriodicityQuery>
{
    private const int LastQuarter = 4;

    /// <summary>Initializes a new instance of the <see cref="GetIntrastatPeriodicityQueryValidator"/> class.</summary>
    public GetIntrastatPeriodicityQueryValidator()
    {
        _ = RuleFor(q => q).Custom(Validate);
    }

    private static void Validate(GetIntrastatPeriodicityQuery query, ValidationContext<GetIntrastatPeriodicityQuery> context)
    {
        IntrastatChecks.RequiredNumber(context, "year", new Optional<int?>(query.Year), IntrastatRules.FirstSupportedYear, IntrastatRules.LastSupportedYear, creating: true);
        IntrastatChecks.RequiredNumber(context, "quarter", new Optional<int?>(query.Quarter), 1, LastQuarter, creating: true);
    }
}
