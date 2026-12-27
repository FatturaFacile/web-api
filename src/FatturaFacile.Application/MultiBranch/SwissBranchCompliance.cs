// <copyright file="SwissBranchCompliance.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Swiss branches: commercial register UID, BUR / REE number, canton, cantonal language and QR-IBAN.</summary>
public sealed partial class SwissBranchCompliance : IBranchCompliance
{
    private static readonly Dictionary<string, string[]> CantonLanguages = new(StringComparer.Ordinal)
    {
        ["AG"] = ["de"],
        ["AI"] = ["de"],
        ["AR"] = ["de"],
        ["BE"] = ["de", "fr"],
        ["BL"] = ["de"],
        ["BS"] = ["de"],
        ["FR"] = ["fr", "de"],
        ["GE"] = ["fr"],
        ["GL"] = ["de"],
        ["GR"] = ["de", "it"],
        ["JU"] = ["fr"],
        ["LU"] = ["de"],
        ["NE"] = ["fr"],
        ["NW"] = ["de"],
        ["OW"] = ["de"],
        ["SG"] = ["de"],
        ["SH"] = ["de"],
        ["SO"] = ["de"],
        ["SZ"] = ["de"],
        ["TG"] = ["de"],
        ["TI"] = ["it"],
        ["UR"] = ["de"],
        ["VD"] = ["fr"],
        ["VS"] = ["fr", "de"],
        ["ZG"] = ["de"],
        ["ZH"] = ["de"],
    };

    [GeneratedRegex(@"^(?:CH)?\d{8,9}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex BurReePattern { get; }

    [GeneratedRegex(@"^CHE-\d{3}\.\d{3}\.\d{3}(?: (?:MWST|TVA|IVA|HR|RC|RF))?$", RegexOptions.CultureInvariant | RegexOptions.IgnoreCase, matchTimeoutMilliseconds: 1000)]
    private static partial Regex UidPattern { get; }

    [GeneratedRegex(@"[\s.\-]", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex SeparatorPattern { get; }

    /// <summary>Tells whether a text is a QR-IBAN: a CH / LI IBAN of 21 characters with a QR-IID from 30000 to 31999.</summary>
    /// <param name="iban">The IBAN without spaces, upper case.</param>
    /// <returns><see langword="true"/> when it is one.</returns>
    public static bool IsQrIban(string iban)
    {
        ArgumentNullException.ThrowIfNull(iban);
        if (!HasQrIbanShape(iban))
        {
            return false;
        }

        var remainder = 0;
        foreach (var character in string.Concat(iban.AsSpan(4), iban.AsSpan(0, 4)))
        {
            remainder = char.IsAsciiDigit(character)
                ? ((remainder * 10) + character - '0') % 97
                : ((remainder * 100) + char.ToUpperInvariant(character) - 'A' + 10) % 97;
        }

        return remainder == 1;
    }

    /// <inheritdoc/>
    public BranchIssue? Validate(Branch branch)
    {
        ArgumentNullException.ThrowIfNull(branch);
        var canton = branch.CantonCode ?? string.Empty;
        if (!CantonLanguages.TryGetValue(canton, out var languages))
        {
            return new BranchIssue("canton_code", "canton_invalid", "The canton is not valid.");
        }

        var address = branch.AddressCountry is not ("CH" or "LI")
            ? new BranchIssue("address_country", "country_not_swiss", "The address of the branch must be in Switzerland or Liechtenstein.")
            : Registry(branch);
        return languages.Contains(branch.DefaultLanguage, StringComparer.Ordinal)
            ? address
            : new BranchIssue("default_language", "language_not_cantonal", "The language must be an official language of the canton.");
    }

    /// <inheritdoc/>
    public BranchLetterheadDto Letterhead(Branch branch)
    {
        ArgumentNullException.ThrowIfNull(branch);
        var languages = CantonLanguages.GetValueOrDefault(branch.CantonCode ?? string.Empty) ?? ["de"];
        return new BranchLetterheadDto
        {
            HeaderHtml = LetterheadText.Header(branch),
            FooterHtml = LetterheadText.Footer(branch, string.Join(" · ", new[] { branch.ZefixBranchUid, branch.BurReeEstablishmentId }.Where(static v => !string.IsNullOrEmpty(v)))),
            Language = languages.Contains(branch.DefaultLanguage, StringComparer.Ordinal) ? branch.DefaultLanguage : languages[0],
            QrIban = branch.QrIban,
            BankAccountId = branch.BankAccountId ?? branch.DefaultBankAccountId,
            Registry = new Dictionary<string, string?>(StringComparer.Ordinal)
            {
                ["bur_ree"] = branch.BurReeEstablishmentId,
                ["zefix_uid"] = branch.ZefixBranchUid,
                ["canton"] = branch.CantonCode,
            },
        };
    }

    private static bool HasQrIbanShape(string iban)
    {
        var swiss = iban.StartsWith("CH", StringComparison.Ordinal) || iban.StartsWith("LI", StringComparison.Ordinal);
        var wellFormed = iban.Length == 21 && iban.All(char.IsAsciiLetterOrDigit);
        return swiss
            && wellFormed
            && int.TryParse(iban.AsSpan(4, 5), System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var iid)
            && iid is >= 30000 and <= 31999;
    }

    private static BranchIssue? Registry(Branch branch)
    {
        if (branch.BurReeEstablishmentId is not { } establishment)
        {
            if (branch.BranchType is BranchType.Headquarters or BranchType.RegisteredBranch)
            {
                return new BranchIssue("bur_ree_establishment_id", "bur_ree_required", "The BUR / REE establishment number is required.");
            }
        }
        else if (!BurReePattern.IsMatch(SeparatorPattern.Replace(establishment, string.Empty).ToUpperInvariant()))
        {
            return new BranchIssue("bur_ree_establishment_id", "bur_ree_invalid", "The BUR / REE establishment number is not valid.");
        }

        if (branch.ZefixBranchUid is not { } uid)
        {
            if (branch.BranchType is BranchType.RegisteredBranch)
            {
                return new BranchIssue("zefix_branch_uid", "zefix_uid_required", "The ZEFIX UID of the branch is required.");
            }
        }
        else if (!UidPattern.IsMatch(uid))
        {
            return new BranchIssue("zefix_branch_uid", "zefix_uid_invalid", "The ZEFIX UID of the branch is not valid (format CHE-123.456.789).");
        }

        return branch.QrIban is { } qrIban && !IsQrIban(qrIban)
            ? new BranchIssue("qr_iban", "qr_iban_invalid", "The QR-IBAN is not valid.")
            : null;
    }
}
