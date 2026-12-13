// <copyright file="ListScanEventsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Wms;
using FluentValidation;

namespace FatturaFacile.Application.Wms.Scanning;

/// <summary>
/// Validates <see cref="ListScanEventsQuery"/>.
/// </summary>
public sealed class ListScanEventsQueryValidator : AbstractValidator<ListScanEventsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListScanEventsQueryValidator"/> class.</summary>
    public ListScanEventsQueryValidator()
    {
        this.Check((query, failures) =>
        {
            WmsRules.UuidFilter(failures, "device_id", query.DeviceId);
            WmsRules.UuidFilter(failures, "warehouse_id", query.WarehouseId);
            WmsRules.UuidFilter(failures, "user_id", query.UserId);
            WmsRules.ChoiceFilter(failures, "workflow", query.Workflow, WmsScanWorkflows.All);
            WmsRules.ChoiceFilter(failures, "signal", query.Signal, WmsScanSignals.All);
            WmsRules.MaxLengthFilter(failures, "search", query.Search, 100);
            if (query.From is { } from && query.To is { } to && to < from)
            {
                ContractRules.Add(failures, "to", "The to field must be a date after or equal to from.");
            }
        });
    }
}
