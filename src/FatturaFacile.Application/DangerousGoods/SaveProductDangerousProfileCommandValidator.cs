// <copyright file="SaveProductDangerousProfileCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FatturaFacile.Application.DangerousGoods.Calculation;
using FatturaFacile.Domain.DangerousGoods;
using FluentValidation;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Validates a dangerous profile.</summary>
public sealed partial class SaveProductDangerousProfileCommandValidator : AbstractValidator<SaveProductDangerousProfileCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveProductDangerousProfileCommandValidator"/> class.</summary>
    public SaveProductDangerousProfileCommandValidator()
    {
        _ = RuleFor(c => c).Custom(Validate);
    }

    [GeneratedRegex("^GHS0[1-9]$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Ghs { get; }

    [GeneratedRegex(@"^(?:EUH|H)\d{3}[A-Za-z]{0,2}(?:\+H\d{3}[A-Za-z]{0,2})*$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Hazard { get; }

    [GeneratedRegex(@"^P\d{3}(?:\+P\d{3})*$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Precaution { get; }

    [GeneratedRegex(@"^\d{2,7}-\d{2}-\d$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Cas { get; }

    [GeneratedRegex(@"^\d{3}-\d{3}-\d$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Ec { get; }

    private static void Validate(SaveProductDangerousProfileCommand c, ValidationContext<SaveProductDangerousProfileCommand> context)
    {
        var check = new DangerousGoodsChecks<SaveProductDangerousProfileCommand>(context, creating: false);
        if (!c.IsDangerousGood.HasValue || c.IsDangerousGood.Value is null)
        {
            context.AddFailure("is_dangerous_good", "The is dangerous good field is required.");
        }

        check.Text("custom_technical_name_it", c.CustomTechnicalNameIt, 300);
        check.Text("custom_technical_name_de", c.CustomTechnicalNameDe, 300);
        check.Text("custom_technical_name_fr", c.CustomTechnicalNameFr, 300);
        check.Text("custom_technical_name_en", c.CustomTechnicalNameEn, 300);
        check.Number("net_explosive_mass_kg", c.NetExplosiveMassKg.Value, 0m, 1_000_000m);
        check.Number("density_kg_l", c.DensityKgL.Value, 0.0001m, 30m);
        check.Number("content_per_unit", c.ContentPerUnit.Value, 0.0001m, 1_000_000m);
        check.Text("content_unit", c.ContentUnit, 2, required: false, v => AdrValues.QuantityBases.Contains(v, StringComparer.Ordinal));
        check.Text("signal_word", c.SignalWord, 10, required: false, v => AdrValues.SignalWords.Contains(v, StringComparer.Ordinal));
        check.List("ghs_pictograms", c.GhsPictograms.Value, 9, Ghs.IsMatch);
        check.List("hazard_statements", c.HazardStatements.Value, 60, Hazard.IsMatch);
        check.List("precautionary_statements", c.PrecautionaryStatements.Value, 80, Precaution.IsMatch);
        check.List("cas_numbers", c.CasNumbers.Value, 50, Cas.IsMatch);
        check.List("ec_numbers", c.EcNumbers.Value, 50, Ec.IsMatch);
        check.Text("ufi_code", c.UfiCode, 19, required: false, v => AdrCodes.NormalizeUfi(v) is not null);
        check.Text("swiss_rpc_szid", c.SwissRpcSzid, 40);
        check.Text("storage_class_trgs510", c.StorageClassTrgs510, 20);
        check.Text("suva_vkf_notes", c.SuvaVkfNotes, 5000);
    }
}
