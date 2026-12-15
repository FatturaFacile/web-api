// <copyright file="ListPickingWavesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Wms;
using FluentValidation;

namespace FatturaFacile.Application.Wms.PickingWaves;

/// <summary>Validates <see cref="ListPickingWavesQuery"/>.</summary>
public sealed class ListPickingWavesQueryValidator : AbstractValidator<ListPickingWavesQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListPickingWavesQueryValidator"/> class.</summary>
    public ListPickingWavesQueryValidator()
    {
        this.Check((query, failures) =>
        {
            WmsRules.UuidFilter(failures, "warehouse_id", query.WarehouseId);
            WmsRules.UuidFilter(failures, "assigned_user_id", query.AssignedUserId);
            WmsRules.ChoiceFilter(failures, "wave_status", query.WaveStatus, WmsPickingWaveStatuses.All);
            WmsRules.ChoiceFilter(failures, "strategy", query.Strategy, WmsPickingStrategies.Values);
            WmsRules.MaxLengthFilter(failures, "search", query.Search, 100);
        });
    }
}
