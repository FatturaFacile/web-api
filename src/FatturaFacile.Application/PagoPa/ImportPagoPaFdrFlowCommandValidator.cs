// <copyright file="ImportPagoPaFdrFlowCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.PagoPa;

/// <summary>Validates <see cref="ImportPagoPaFdrFlowCommand"/>.</summary>
public sealed class ImportPagoPaFdrFlowCommandValidator : AbstractValidator<ImportPagoPaFdrFlowCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ImportPagoPaFdrFlowCommandValidator"/> class.</summary>
    public ImportPagoPaFdrFlowCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) => PagoPaIngestRules.Check(context, command.ConfigId, command.Format, command.Payload));
    }
}
