// <copyright file="SaveAdrUnCatalogEntryCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DangerousGoods.Calculation;
using FatturaFacile.Domain.DangerousGoods;
using FluentValidation;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Validates a catalogue entry; creation needs the required fields.</summary>
public sealed class SaveAdrUnCatalogEntryCommandValidator : AbstractValidator<SaveAdrUnCatalogEntryCommand>
{
    private static readonly string[] LimitedUnits = ["ML", "G", "L", "KG"];

    /// <summary>Initializes a new instance of the <see cref="SaveAdrUnCatalogEntryCommandValidator"/> class.</summary>
    public SaveAdrUnCatalogEntryCommandValidator()
    {
        _ = RuleFor(c => c).Custom(Validate);
    }

    private static void Validate(SaveAdrUnCatalogEntryCommand c, ValidationContext<SaveAdrUnCatalogEntryCommand> context)
    {
        var check = new DangerousGoodsChecks<SaveAdrUnCatalogEntryCommand>(context, c.Id is null);
        check.Text("un_number", c.UnNumber, 4, required: true, v => v.Length == 4 && v.All(char.IsAsciiDigit));
        check.Text("proper_shipping_name_it", c.ProperShippingNameIt, 300, required: true);
        check.Text("proper_shipping_name_de", c.ProperShippingNameDe, 300, required: true);
        check.Text("proper_shipping_name_fr", c.ProperShippingNameFr, 300, required: true);
        check.Text("proper_shipping_name_en", c.ProperShippingNameEn, 300, required: true);
        check.Text("hazard_class", c.HazardClass, 4, required: true, v => AdrValues.HazardClasses.Contains(v, StringComparer.Ordinal));
        check.Text("classification_code", c.ClassificationCode, 10);
        check.Text("packing_group", c.PackingGroup, 3, required: false, v => AdrValues.PackingGroups.Contains(v, StringComparer.Ordinal));
        check.Present("labels", c.Labels);
        check.List("labels", c.Labels.Value, 20, v => v.Length <= 6);
        check.Text("tunnel_restriction_code", c.TunnelRestrictionCode, 12, required: false, v => AdrCodes.NormalizeTunnel(v) is not null);
        check.Present("transport_category", c.TransportCategory);
        check.Number("transport_category", c.TransportCategory.Value, 0, 4);
        check.Text("quantity_basis", c.QuantityBasis, 2, required: true, v => AdrValues.QuantityBases.Contains(v, StringComparer.Ordinal));
        check.Number("lq_max_quantity", c.LqMaxQuantity.Value, 0, 1_000_000);
        check.Text("lq_unit", c.LqUnit, 2, required: false, v => LimitedUnits.Contains(v, StringComparer.Ordinal));
        check.Text("eq_code", c.EqCode, 3, required: false, v => v.Length == 2 && v[0] == 'E' && v[1] is >= '0' and <= '5');
        check.List("special_provisions", c.SpecialProvisions.Value, 100, v => v.Length <= 20);
    }
}
