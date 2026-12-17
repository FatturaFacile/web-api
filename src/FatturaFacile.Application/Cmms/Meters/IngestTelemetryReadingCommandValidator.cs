// <copyright file="IngestTelemetryReadingCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Cmms.Meters;

/// <summary>Validates <see cref="IngestTelemetryReadingCommand"/>.</summary>
public sealed class IngestTelemetryReadingCommandValidator : AbstractValidator<IngestTelemetryReadingCommand>
{
    /// <summary>Initializes a new instance of the <see cref="IngestTelemetryReadingCommandValidator"/> class.</summary>
    public IngestTelemetryReadingCommandValidator()
    {
        this.Check((command, failures) => TelemetryRules.Check(failures, command.Reading, string.Empty));
    }
}
