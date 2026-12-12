// <copyright file="SkipTaskCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Wms;
using FluentValidation;

namespace FatturaFacile.Application.Wms.Tasks;

/// <summary>
/// Validates <see cref="SkipTaskCommand"/>.
/// </summary>
public sealed class SkipTaskCommandValidator : AbstractValidator<SkipTaskCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SkipTaskCommandValidator"/> class.
    /// </summary>
    public SkipTaskCommandValidator()
    {
        this.Check((command, failures) => ContractRules.Text(failures, "reason", command.Reason, Presence.Required, WmsTask.ReasonMaxLength));
    }
}
