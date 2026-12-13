// <copyright file="ListManifestsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Wms;
using FluentValidation;

namespace FatturaFacile.Application.Wms.Manifests;

/// <summary>
/// Validates <see cref="ListManifestsQuery"/>.
/// </summary>
public sealed class ListManifestsQueryValidator : AbstractValidator<ListManifestsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListManifestsQueryValidator"/> class.</summary>
    public ListManifestsQueryValidator()
    {
        this.Check((query, failures) =>
        {
            WmsRules.UuidFilter(failures, "warehouse_id", query.WarehouseId);
            WmsRules.UuidFilter(failures, "shipping_carrier_id", query.ShippingCarrierId);
            WmsRules.ChoiceFilter(failures, "status", query.Status, [WmsCarrierManifest.Closed]);
        });
    }
}
