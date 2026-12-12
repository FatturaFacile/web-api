// <copyright file="UpdateScanSyncSettingsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Wms;
using FluentValidation;

namespace FatturaFacile.Application.Wms.ScanSync;

/// <summary>
/// Validates <see cref="UpdateScanSyncSettingsCommand"/>.
/// </summary>
public sealed class UpdateScanSyncSettingsCommandValidator : AbstractValidator<UpdateScanSyncSettingsCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateScanSyncSettingsCommandValidator"/> class.
    /// </summary>
    public UpdateScanSyncSettingsCommandValidator()
    {
        this.Check((command, failures) => ContractRules.OneOf(failures, "conflict_policy", command.ConflictPolicy, Presence.Required, WmsScanConflictPolicies.All));
    }
}
