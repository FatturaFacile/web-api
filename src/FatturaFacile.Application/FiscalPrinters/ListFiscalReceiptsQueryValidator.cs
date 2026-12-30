// <copyright file="ListFiscalReceiptsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FiscalPrinters;
using FluentValidation;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>Validates the filters of the documents.</summary>
public sealed class ListFiscalReceiptsQueryValidator : AbstractValidator<ListFiscalReceiptsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListFiscalReceiptsQueryValidator"/> class.</summary>
    public ListFiscalReceiptsQueryValidator()
    {
        _ = RuleFor(q => q.DocumentType).Must(v => v is null || FiscalDocumentTypes.All.Contains(v, StringComparer.Ordinal)).OverridePropertyName("document_type");
        _ = RuleFor(q => q.TransmissionStatus).Must(v => v is null || FiscalTransmissionStatuses.All.Contains(v, StringComparer.Ordinal)).OverridePropertyName("transmission_status");
        _ = RuleFor(q => q.To).Must((q, v) => v is null || q.From is null || v >= q.From).OverridePropertyName("to");
        _ = RuleFor(q => q.Page).GreaterThan(0).OverridePropertyName("page");
        _ = RuleFor(q => q.PerPage).InclusiveBetween(1, 100).OverridePropertyName("per_page");
    }
}
