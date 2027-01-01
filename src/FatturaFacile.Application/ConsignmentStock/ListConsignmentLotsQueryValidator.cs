// <copyright file="ListConsignmentLotsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ConsignmentStock;
using FluentValidation;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// Validates <see cref="ListConsignmentLotsQuery"/>.
/// </summary>
public sealed class ListConsignmentLotsQueryValidator : AbstractValidator<ListConsignmentLotsQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ListConsignmentLotsQueryValidator"/> class.
    /// </summary>
    public ListConsignmentLotsQueryValidator()
    {
        _ = RuleFor(q => q.Direction).Must(v => string.IsNullOrEmpty(v) || ConsignmentVocabulary.Directions.Contains(v, StringComparer.Ordinal)).OverridePropertyName("direction").WithMessage("The selected direction is invalid.");
        _ = RuleFor(q => q.Status).Must(v => string.IsNullOrEmpty(v) || ConsignmentVocabulary.LotStatuses.Contains(v, StringComparer.Ordinal)).OverridePropertyName("status").WithMessage("The selected status is invalid.");
        _ = RuleFor(q => q.TrafficLight).Must(v => string.IsNullOrEmpty(v) || ConsignmentVocabulary.TrafficLights.Contains(v, StringComparer.Ordinal)).OverridePropertyName("traffic_light").WithMessage("The selected traffic light is invalid.");
    }
}
