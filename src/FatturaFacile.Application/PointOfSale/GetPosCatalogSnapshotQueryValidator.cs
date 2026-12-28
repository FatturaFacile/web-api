// <copyright file="GetPosCatalogSnapshotQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Validates <see cref="GetPosCatalogSnapshotQuery"/>.</summary>
public sealed class GetPosCatalogSnapshotQueryValidator : AbstractValidator<GetPosCatalogSnapshotQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetPosCatalogSnapshotQueryValidator"/> class.</summary>
    public GetPosCatalogSnapshotQueryValidator()
    {
        _ = RuleFor(q => q.PosTerminalId).NotEmpty().OverridePropertyName("pos_terminal_id");
    }
}
