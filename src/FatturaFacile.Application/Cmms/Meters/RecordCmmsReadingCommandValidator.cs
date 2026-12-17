// <copyright file="RecordCmmsReadingCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Cmms.Meters;

/// <summary>Validates <see cref="RecordCmmsReadingCommand"/>.</summary>
public sealed class RecordCmmsReadingCommandValidator : AbstractValidator<RecordCmmsReadingCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RecordCmmsReadingCommandValidator"/> class.</summary>
    public RecordCmmsReadingCommandValidator()
    {
        this.Check((command, failures) => TelemetryRules.Check(failures, command.Reading, string.Empty));
    }
}
