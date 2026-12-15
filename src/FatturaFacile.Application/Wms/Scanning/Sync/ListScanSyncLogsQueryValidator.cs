// <copyright file="ListScanSyncLogsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Wms;
using FluentValidation;

namespace FatturaFacile.Application.Wms.Scanning.Sync;

/// <summary>Validates <see cref="ListScanSyncLogsQuery"/>.</summary>
public sealed class ListScanSyncLogsQueryValidator : AbstractValidator<ListScanSyncLogsQuery>
{
    private static readonly string[] Statuses = [WmsScanSyncStatuses.Processed, WmsScanSyncStatuses.Conflict, WmsScanSyncStatuses.Resolved, WmsScanSyncStatuses.Discarded];

    /// <summary>Initializes a new instance of the <see cref="ListScanSyncLogsQueryValidator"/> class.</summary>
    public ListScanSyncLogsQueryValidator()
    {
        this.Check((query, failures) =>
        {
            WmsRules.UuidFilter(failures, "device_id", query.DeviceId);
            WmsRules.UuidFilter(failures, "user_id", query.UserId);
            WmsRules.ChoiceFilter(failures, "workflow", query.Workflow, WmsScanWorkflows.Guided);
            WmsRules.ChoiceFilter(failures, "sync_status", query.SyncStatus, Statuses);
            if (query.From is { } from && query.To is { } to && to < from)
            {
                ContractRules.Add(failures, "to", "The to field must be a date after or equal to from.");
            }
        });
    }
}
