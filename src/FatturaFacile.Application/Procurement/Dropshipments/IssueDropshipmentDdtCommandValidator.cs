// <copyright file="IssueDropshipmentDdtCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Fulfilment;
using FluentValidation;

namespace FatturaFacile.Application.Procurement.Dropshipments;

/// <summary>
/// Validates the transport details of a custom transport document (Laravel "IssueDropshipmentDdtRequest").
/// </summary>
public sealed class IssueDropshipmentDdtCommandValidator : AbstractValidator<IssueDropshipmentDdtCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="IssueDropshipmentDdtCommandValidator"/> class.
    /// </summary>
    public IssueDropshipmentDdtCommandValidator()
    {
        _ = RuleFor(c => c.Transport).Custom((transport, context) =>
        {
            FulfilmentValidation.OptionalText(transport.Carrier, "carrier", 120, context);
            FulfilmentValidation.OptionalText(transport.TrackingNumber, "tracking_number", 120, context);
            DropshipValidation.AtLeast(transport.Packages, 1m, "packages", context);
            DropshipValidation.AtLeast(transport.GrossWeight, 0m, "gross_weight", context);
            FulfilmentValidation.OptionalText(transport.TransportBy, "transport_by", 40, context);
        });
    }
}
