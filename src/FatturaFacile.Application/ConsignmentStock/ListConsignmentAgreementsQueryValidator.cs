// <copyright file="ListConsignmentAgreementsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ConsignmentStock;
using FluentValidation;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// Validates <see cref="ListConsignmentAgreementsQuery"/>.
/// </summary>
public sealed class ListConsignmentAgreementsQueryValidator : AbstractValidator<ListConsignmentAgreementsQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ListConsignmentAgreementsQueryValidator"/> class.
    /// </summary>
    public ListConsignmentAgreementsQueryValidator()
    {
        _ = RuleFor(q => q.Direction).Must(v => string.IsNullOrEmpty(v) || ConsignmentVocabulary.Directions.Contains(v, StringComparer.Ordinal)).OverridePropertyName("direction").WithMessage("The selected direction is invalid.");
        _ = RuleFor(q => q.Status).Must(v => string.IsNullOrEmpty(v) || ConsignmentVocabulary.AgreementStatuses.Contains(v, StringComparer.Ordinal)).OverridePropertyName("status").WithMessage("The selected status is invalid.");
    }
}
