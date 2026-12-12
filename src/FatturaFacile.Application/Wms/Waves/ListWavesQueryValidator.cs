// <copyright file="ListWavesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Wms;
using FluentValidation;

namespace FatturaFacile.Application.Wms.Waves;

/// <summary>
/// Validates <see cref="ListWavesQuery"/> (the inline rules of the Laravel "WaveController::index").
/// </summary>
public sealed class ListWavesQueryValidator : AbstractValidator<ListWavesQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ListWavesQueryValidator"/> class.
    /// </summary>
    public ListWavesQueryValidator()
    {
        this.Check((query, failures) =>
        {
            WmsRules.UuidFilter(failures, "warehouse_id", query.WarehouseId);
            WmsRules.ChoiceFilter(failures, "status", query.Status, WmsWaveStatuses.All);
        });
    }
}
