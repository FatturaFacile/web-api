// <copyright file="GetShipmentLabelCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Wms.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.Shipments;

/// <summary>
/// Validates the label format.
/// </summary>
public sealed class GetShipmentLabelCommandValidator : AbstractValidator<GetShipmentLabelCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetShipmentLabelCommandValidator"/> class.
    /// </summary>
    public GetShipmentLabelCommandValidator()
    {
            this.Check((command, failures) => WmsRules.ChoiceFilter(failures, "format", command.Format, ["zpl", "pdf"]));
    }
}
