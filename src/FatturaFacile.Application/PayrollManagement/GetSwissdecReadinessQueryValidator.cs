// <copyright file="GetSwissdecReadinessQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Checks <see cref="GetSwissdecReadinessQuery"/>.</summary>
public sealed class GetSwissdecReadinessQueryValidator : AbstractValidator<GetSwissdecReadinessQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetSwissdecReadinessQueryValidator"/> class.</summary>
    public GetSwissdecReadinessQueryValidator()
    {
        _ = RuleFor(c => c).Custom((request, context) => SwissdecRules.Check(request.Year, request.Version, context));
    }
}
