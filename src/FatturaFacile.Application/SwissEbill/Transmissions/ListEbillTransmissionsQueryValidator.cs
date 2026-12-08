// <copyright file="ListEbillTransmissionsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SwissEbill.Transmissions;

/// <summary>
/// Validates <see cref="ListEbillTransmissionsQuery"/>.
/// </summary>
public sealed class ListEbillTransmissionsQueryValidator : AbstractValidator<ListEbillTransmissionsQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ListEbillTransmissionsQueryValidator"/> class.
    /// </summary>
    public ListEbillTransmissionsQueryValidator()
    {
        _ = RuleFor(q => q.Filter).SetValidator(new EbillTransmissionFilterValidator()).OverridePropertyName(string.Empty);
    }
}
