// <copyright file="IngestTelemetryBatchCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Cmms.Meters;

/// <summary>Validates <see cref="IngestTelemetryBatchCommand"/>.</summary>
public sealed class IngestTelemetryBatchCommandValidator : AbstractValidator<IngestTelemetryBatchCommand>
{
    /// <summary>Initializes a new instance of the <see cref="IngestTelemetryBatchCommandValidator"/> class.</summary>
    public IngestTelemetryBatchCommandValidator()
    {
        this.Check((command, failures) =>
        {
            if (command.Readings is not { Count: > 0 and <= 500 } messages)
            {
                ContractRules.Add(failures, "readings", "The readings field must have between 1 and 500 items.");
                return;
            }

            for (var index = 0; index < messages.Count; index++)
            {
                TelemetryRules.Check(failures, messages[index], string.Create(CultureInfo.InvariantCulture, $"readings.{index}."));
            }
        });
    }
}
