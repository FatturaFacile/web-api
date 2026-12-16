// <copyright file="ListPackingSessionsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Wms.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>Validates <see cref="ListPackingSessionsQuery"/>.</summary>
public sealed class ListPackingSessionsQueryValidator : AbstractValidator<ListPackingSessionsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListPackingSessionsQueryValidator"/> class.</summary>
    public ListPackingSessionsQueryValidator()
    {
        this.Check((query, failures) =>
        {
            WmsRules.UuidFilter(failures, "wave_id", query.WaveId);
            WmsRules.MaxLengthFilter(failures, "status", query.Status, 30);
        });
    }
}
