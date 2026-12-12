// <copyright file="ListShipmentsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Wms;
using FluentValidation;

namespace FatturaFacile.Application.Wms.Shipments;

/// <summary>
/// Validates the shipment filters.
/// </summary>
public sealed class ListShipmentsQueryValidator : AbstractValidator<ListShipmentsQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ListShipmentsQueryValidator"/> class.
    /// </summary>
    public ListShipmentsQueryValidator()
    {
            this.Check((query, failures) =>
            {
                WmsRules.UuidFilter(failures, "warehouse_id", query.WarehouseId);
                WmsRules.ChoiceFilter(failures, "status", query.Status, WmsShipmentStatuses.All);
                WmsRules.MaxLengthFilter(failures, "search", query.Search, 100);
            });
    }
}
