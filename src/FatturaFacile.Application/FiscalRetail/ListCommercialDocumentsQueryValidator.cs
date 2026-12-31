// <copyright file="ListCommercialDocumentsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;
using FluentValidation;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Validates <see cref="ListCommercialDocumentsQuery"/>.</summary>
public sealed class ListCommercialDocumentsQueryValidator : AbstractValidator<ListCommercialDocumentsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListCommercialDocumentsQueryValidator"/> class.</summary>
    public ListCommercialDocumentsQueryValidator()
    {
        _ = RuleFor(q => q.DocumentType)
            .Must(t => t is null
                || string.Equals(t, CommercialDocument.SaleType, StringComparison.Ordinal)
                || string.Equals(t, CommercialDocument.VoidType, StringComparison.Ordinal)
                || string.Equals(t, CommercialDocument.ReturnType, StringComparison.Ordinal))
            .OverridePropertyName("document_type");
        _ = RuleFor(q => q.GatewayStatus).MaximumLength(30).OverridePropertyName("gateway_status");
    }
}
