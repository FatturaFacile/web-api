// <copyright file="ItalianBranchCompliance.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Italian local units: REA office province and local unit number.</summary>
public sealed class ItalianBranchCompliance : IBranchCompliance
{
    private static readonly HashSet<string> Provinces = new(
        ("AG AL AN AO AP AQ AR AT AV BA BG BI BL BN BO BR BS BT BZ CA CB CE CH CL CN CO CR CS CT CZ EN FC FE FG FI FM FR GE GO GR IM IS KR LC LE LI LO LT LU MB MC ME "
        + "MI MN MO MS MT NA NO NU OR PA PC PD PE PG PI PN PO PR PT PU PV PZ RA RC RE RG RI RM RN RO SA SI SO SP SR SS SU SV TA TE TN TO TP TR TS TV UD VA VB VC VE VI VR VT VV").Split(' '),
        StringComparer.Ordinal);

    private static readonly string[] Languages = ["it", "de", "fr", "en"];

    /// <inheritdoc/>
    public BranchIssue? Validate(Branch branch)
    {
        ArgumentNullException.ThrowIfNull(branch);
        var registered = branch.BranchType is BranchType.Headquarters or BranchType.RegisteredBranch;
        if (branch.ReaOfficeProvince is not { } province)
        {
            if (registered)
            {
                return new BranchIssue("rea_office_province", "rea_province_required", "The REA office province is required.");
            }
        }
        else if (!Provinces.Contains(province))
        {
            return new BranchIssue("rea_office_province", "rea_province_invalid", "The REA province is not valid.");
        }

        if (branch.ReaLocalUnitNumber is not { } unit)
        {
            if (branch.BranchType is BranchType.RegisteredBranch)
            {
                return new BranchIssue("rea_local_unit_number", "rea_unit_required", "The REA local unit number is required.");
            }
        }
        else if (unit.Length > 8 || !unit.All(char.IsAsciiDigit))
        {
            return new BranchIssue("rea_local_unit_number", "rea_unit_invalid", "The REA local unit number is not valid (digits only, up to 8).");
        }

        var language = Languages.Contains(branch.DefaultLanguage, StringComparer.Ordinal)
            ? null
            : new BranchIssue("default_language", "language_invalid", "The language of the documents is not valid.");
        return string.Equals(branch.AddressCountry, "IT", StringComparison.Ordinal)
            ? language
            : new BranchIssue("address_country", "country_not_italian", "The address of the branch must be in Italy.");
    }

    /// <inheritdoc/>
    public BranchLetterheadDto Letterhead(Branch branch)
    {
        ArgumentNullException.ThrowIfNull(branch);
        var rea = branch is { ReaOfficeProvince: { } province, ReaLocalUnitNumber: { } unit } ? province + "-" + unit : null;
        return new BranchLetterheadDto
        {
            HeaderHtml = LetterheadText.Header(branch),
            FooterHtml = LetterheadText.Footer(branch, rea is null ? string.Empty : "REA " + rea),
            Language = branch.DefaultLanguage,
            BankAccountId = branch.BankAccountId ?? branch.DefaultBankAccountId,
            Registry = new Dictionary<string, string?>(StringComparer.Ordinal) { ["rea"] = rea, ["province"] = branch.ReaOfficeProvince },
        };
    }
}
