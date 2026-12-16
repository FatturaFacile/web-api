// <copyright file="ListPickingTasksQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Wms.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.PickingTasks;

/// <summary>Validates <see cref="ListPickingTasksQuery"/>.</summary>
public sealed class ListPickingTasksQueryValidator : AbstractValidator<ListPickingTasksQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListPickingTasksQueryValidator"/> class.</summary>
    public ListPickingTasksQueryValidator()
    {
        this.Check((query, failures) =>
        {
            WmsRules.UuidFilter(failures, "wave_id", query.WaveId);
            WmsRules.UuidFilter(failures, "assigned_user_id", query.AssignedUserId);
            WmsRules.MaxLengthFilter(failures, "status", query.Status, 30);
            WmsRules.BooleanFilter(failures, "mine", query.Mine);
        });
    }
}
