// <copyright file="ConfirmPickingTaskBatchCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.PickingTasks;

/// <summary>Validates <see cref="ConfirmPickingTaskBatchCommand"/>.</summary>
public sealed class ConfirmPickingTaskBatchCommandValidator : AbstractValidator<ConfirmPickingTaskBatchCommand>
{
    /// <summary>The most stops one request confirms.</summary>
    public const int MaxLines = 500;

    /// <summary>Initializes a new instance of the <see cref="ConfirmPickingTaskBatchCommandValidator"/> class.</summary>
    public ConfirmPickingTaskBatchCommandValidator()
    {
        this.Check((command, failures) =>
        {
            if (command.LineIds.Value is not { } ids)
            {
                ContractRules.Add(failures, "line_ids", "The line ids field is required.");
                return;
            }

            if (ids.Count == 0)
            {
                ContractRules.Add(failures, "line_ids", "The line ids field must have at least 1 items.");
            }
            else if (ids.Count > MaxLines)
            {
                ContractRules.Add(failures, "line_ids", "The line ids field must not have more than 500 items.");
            }

            for (var index = 0; index < ids.Count; index++)
            {
                if (!Guid.TryParse(ids[index], out _))
                {
                    ContractRules.Add(failures, string.Create(CultureInfo.InvariantCulture, $"line_ids.{index}"), string.Create(CultureInfo.InvariantCulture, $"The line_ids.{index} field must be a valid UUID."));
                }
            }
        });
    }
}
