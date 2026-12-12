// <copyright file="ListTasksQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Wms;
using FluentValidation;

namespace FatturaFacile.Application.Wms.Tasks;

/// <summary>
/// Validates <see cref="ListTasksQuery"/>.
/// </summary>
public sealed class ListTasksQueryValidator : AbstractValidator<ListTasksQuery>
{
    /// <summary>The longest search text.</summary>
    public const int SearchMaxLength = 100;

    /// <summary>
    /// Initializes a new instance of the <see cref="ListTasksQueryValidator"/> class.
    /// </summary>
    public ListTasksQueryValidator()
    {
        this.Check((query, failures) =>
        {
            WmsRules.UuidFilter(failures, "warehouse_id", query.WarehouseId);
            WmsRules.UuidFilter(failures, "assigned_to", query.AssignedTo);
            WmsRules.UuidFilter(failures, "wave_id", query.WaveId);
            WmsRules.ChoiceFilter(failures, "task_type", query.TaskType, WmsTaskTypes.All);
            WmsRules.ChoiceFilter(failures, "status", query.Status, WmsTaskStatuses.All);
            WmsRules.MaxLengthFilter(failures, "search", query.Search, SearchMaxLength);
        });
    }
}
