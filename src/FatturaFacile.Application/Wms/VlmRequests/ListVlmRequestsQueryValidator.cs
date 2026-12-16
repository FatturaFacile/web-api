// <copyright file="ListVlmRequestsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Wms;
using FluentValidation;

namespace FatturaFacile.Application.Wms.VlmRequests;

/// <summary>
/// Validates the filters of <see cref="ListVlmRequestsQuery"/>.
/// </summary>
public sealed class ListVlmRequestsQueryValidator : AbstractValidator<ListVlmRequestsQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ListVlmRequestsQueryValidator"/> class.
    /// </summary>
    public ListVlmRequestsQueryValidator()
    {
        this.Check((query, failures) =>
        {
            WmsRules.UuidFilter(failures, "vlm_device_id", query.VlmDeviceId);
            WmsRules.ChoiceFilter(failures, "status", query.Status, WmsVlmRequestStatuses.All);
            WmsRules.ChoiceFilter(failures, "request_type", query.RequestType, WmsVlmRequestTypes.All);
            WmsRules.UuidFilter(failures, "picking_task_id", query.PickingTaskId);
        });
    }
}
