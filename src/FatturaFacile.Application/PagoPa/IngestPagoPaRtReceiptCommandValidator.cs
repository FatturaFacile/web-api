// <copyright file="IngestPagoPaRtReceiptCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.PagoPa;

/// <summary>Validates <see cref="IngestPagoPaRtReceiptCommand"/>.</summary>
public sealed class IngestPagoPaRtReceiptCommandValidator : AbstractValidator<IngestPagoPaRtReceiptCommand>
{
    /// <summary>Initializes a new instance of the <see cref="IngestPagoPaRtReceiptCommandValidator"/> class.</summary>
    public IngestPagoPaRtReceiptCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) => PagoPaIngestRules.Check(context, command.ConfigId, command.Format, command.Payload));
    }
}
