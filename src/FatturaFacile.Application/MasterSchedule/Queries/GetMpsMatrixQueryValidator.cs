// <copyright file="GetMpsMatrixQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.MasterSchedule.Queries;

/// <summary>Validates <see cref="GetMpsMatrixQuery"/>.</summary>
public sealed class GetMpsMatrixQueryValidator : AbstractValidator<GetMpsMatrixQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetMpsMatrixQueryValidator"/> class.</summary>
    public GetMpsMatrixQueryValidator()
    {
        _ = RuleFor(q => q.WarehouseId).Must(v => string.IsNullOrEmpty(v) || Guid.TryParse(v, out _)).OverridePropertyName("warehouse_id").WithMessage("The warehouse id is invalid.");
        _ = RuleFor(q => q.Search).MaximumLength(100).OverridePropertyName("search");
    }
}
