// <copyright file="SupplierCatalogApplier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.Application.Procurement.Catalogs;

/// <summary>
/// Copies the fields that were sent in a request onto a catalogue entry (shared by the registration and the update).
/// </summary>
public static class SupplierCatalogApplier
{
    /// <summary>
    /// Applies the fields of the input that are present; the validator already refused an explicit null for the fields that
    /// always have a value.
    /// </summary>
    /// <param name="catalog">The entry.</param>
    /// <param name="input">The request fields.</param>
    public static void Apply(SupplierCatalog catalog, SupplierCatalogInput input)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(input);
        if (input.SupplierPartNumber.HasValue)
        {
            catalog.SetPartNumber(ProcurementInputs.Text(input.SupplierPartNumber.Value)!);
        }

        if (input.Name.HasValue)
        {
            catalog.SetName(ProcurementInputs.Text(input.Name.Value)!);
        }

        if (input.InternalSku.HasValue)
        {
            catalog.SetInternalSku(ProcurementInputs.Text(input.InternalSku.Value));
        }

        if (input.Description.HasValue)
        {
            catalog.SetDescription(ProcurementInputs.Text(input.Description.Value));
        }

        if (input.Uom.HasValue)
        {
            catalog.SetUom(ProcurementInputs.Text(input.Uom.Value)!);
        }

        if (input.LeadTimeDays.Value is { } days)
        {
            catalog.SetLeadTimeDays(days);
        }

        if (input.MinimumOrderQuantity.Value is { } quantity)
        {
            catalog.SetMinimumOrderQuantity(quantity);
        }

        if (input.IsActive.Value is { } active)
        {
            catalog.SetActive(active);
        }
    }
}
