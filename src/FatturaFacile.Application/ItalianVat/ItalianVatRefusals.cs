// <copyright file="ItalianVatRefusals.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.ItalianVat;

/// <summary>
/// The refusals of the Italian VAT API (Laravel "ItalianVatException"). The problem code is the Laravel error code with the
/// prefix <see cref="CodePrefix"/>; it is also the translation key under "problems.".
/// </summary>
public static class ItalianVatRefusals
{
    /// <summary>The prefix of every Italian VAT problem code.</summary>
    public const string CodePrefix = "italian_vat_";

    /// <summary>The code of a sectional that does not exist.</summary>
    public const string SectionNotFound = CodePrefix + "section_not_found";

    /// <summary>The code of a register line that does not exist.</summary>
    public const string EntryNotFound = CodePrefix + "entry_not_found";

    /// <summary>The code of a definitive print that does not exist.</summary>
    public const string PrintNotFound = CodePrefix + "print_not_found";

    /// <summary>The code of a printed line that cannot be changed.</summary>
    public const string EntryLocked = CodePrefix + "register_entry_locked";

    /// <summary>The code of a period closed by a definitive print.</summary>
    public const string PeriodLocked = CodePrefix + "period_locked";

    /// <summary>The code of a goods sectional used as a VAT register.</summary>
    public const string SectionIsGoodsRegister = CodePrefix + "section_is_goods_register";

    /// <summary>The code of an inactive sectional.</summary>
    public const string SectionInactive = CodePrefix + "section_inactive";

    /// <summary>The code of an unknown document kind.</summary>
    public const string DocumentKindInvalid = CodePrefix + "document_kind_invalid";

    /// <summary>The code of a VAT amount that does not match the base and rate.</summary>
    public const string VatAmountMismatch = CodePrefix + "vat_amount_mismatch";

    /// <summary>The code of an operation without VAT and without nature.</summary>
    public const string VatNatureRequired = CodePrefix + "vat_nature_required";

    /// <summary>The code of an unknown VAT nature.</summary>
    public const string VatNatureInvalid = CodePrefix + "vat_nature_invalid";

    /// <summary>The code of a deduction percentage out of range.</summary>
    public const string DeductionPercentageInvalid = CodePrefix + "deduction_percentage_invalid";

    /// <summary>The code of a print date in the future or outside the year.</summary>
    public const string PrintPeriodInvalid = CodePrefix + "print_period_invalid";

    /// <summary>The code of a print without lines.</summary>
    public const string NothingToPrint = CodePrefix + "print_nothing_to_print";

    /// <summary>The code of a gap in the protocol numbers.</summary>
    public const string ProtocolGap = CodePrefix + "print_protocol_gap";

    /// <summary>Creates the refusal of an unknown sectional.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException SectionMissing() => new(SectionNotFound, "The sectional does not exist.", parameters: null);

    /// <summary>Creates the refusal of an unknown register line.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException EntryMissing() => new(EntryNotFound, "The register line does not exist.", parameters: null);

    /// <summary>Creates the refusal of an unknown print.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException PrintMissing() => new(PrintNotFound, "The print does not exist.", parameters: null);

    /// <summary>Creates the refusal of a change to a printed line.</summary>
    /// <param name="protocol">The protocol number.</param>
    /// <returns>The conflict.</returns>
    public static ConflictException Locked(int protocol) => new(
        EntryLocked,
        string.Create(System.Globalization.CultureInfo.InvariantCulture, $"Protocol {protocol} is locked by a definitive print and cannot be changed: register a reversal instead."),
        Parameters(("protocol", protocol)));

    /// <summary>Creates the refusal of a line in a closed period.</summary>
    /// <param name="until">The last closed day.</param>
    /// <returns>The conflict.</returns>
    public static ConflictException Closed(DateOnly until)
    {
        var day = until.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        return new ConflictException(PeriodLocked, $"The period is closed by a definitive print up to {day}.", Parameters(("until", day)));
    }

    /// <summary>Creates the refusal of a goods sectional used as a VAT register.</summary>
    /// <returns>The violation (422).</returns>
    public static BusinessRuleViolationException GoodsRegister() =>
        new(SectionIsGoodsRegister, "Goods on account of third parties are recorded in the goods register, not in a VAT register.");

    /// <summary>Creates the refusal of an inactive sectional.</summary>
    /// <param name="code">The sectional code.</param>
    /// <returns>The violation (422).</returns>
    public static BusinessRuleViolationException Inactive(string code) =>
        new(SectionInactive, $"The sectional {code} is not active.", Parameters(("code", code)));

    /// <summary>Creates the refusal of an unknown document kind.</summary>
    /// <param name="kind">The kind.</param>
    /// <returns>The violation (422).</returns>
    public static BusinessRuleViolationException KindInvalid(string kind) =>
        new(DocumentKindInvalid, $"The document kind {kind} is not valid.", Parameters(("kind", kind)));

    /// <summary>Creates the refusal of a VAT amount that does not match.</summary>
    /// <param name="expected">The expected VAT.</param>
    /// <param name="given">The given VAT.</param>
    /// <returns>The violation (422).</returns>
    public static BusinessRuleViolationException VatMismatch(decimal expected, decimal given)
    {
        var expectedText = ItalianVatMoney.Text(expected);
        var givenText = ItalianVatMoney.Text(given);
        return new BusinessRuleViolationException(
            VatAmountMismatch,
            $"The VAT amount {givenText} does not match the taxable amount and rate ({expectedText} expected).",
            Parameters(("expected", expectedText), ("given", givenText)));
    }

    /// <summary>Creates the refusal of a missing nature.</summary>
    /// <returns>The violation (422).</returns>
    public static BusinessRuleViolationException NatureRequired() => new(VatNatureRequired, "An operation without VAT needs its nature (N1 to N7).");

    /// <summary>Creates the refusal of an unknown nature.</summary>
    /// <param name="nature">The nature.</param>
    /// <returns>The violation (422).</returns>
    public static BusinessRuleViolationException NatureInvalid(string nature) =>
        new(VatNatureInvalid, $"The VAT nature {nature} is not valid.", Parameters(("nature", nature)));

    /// <summary>Creates the refusal of a deduction percentage out of range.</summary>
    /// <returns>The violation (422).</returns>
    public static BusinessRuleViolationException PercentageInvalid() => new(DeductionPercentageInvalid, "The deduction percentage must be between 0 and 100.");

    /// <summary>Creates the refusal of an invalid print date.</summary>
    /// <returns>The violation (422).</returns>
    public static BusinessRuleViolationException PrintDateInvalid() => new(PrintPeriodInvalid, "The print date cannot be in the future and must fall in the register year.");

    /// <summary>Creates the refusal of an empty print.</summary>
    /// <returns>The violation (422).</returns>
    public static BusinessRuleViolationException EmptyPrint() => new(NothingToPrint, "There are no lines to print up to that date.");

    /// <summary>Creates the refusal of a gap in the protocol numbers.</summary>
    /// <param name="expected">The expected protocol.</param>
    /// <param name="found">The found protocol.</param>
    /// <returns>The violation (422).</returns>
    public static BusinessRuleViolationException Gap(int expected, int found) => new(
        ProtocolGap,
        string.Create(System.Globalization.CultureInfo.InvariantCulture, $"The protocol numbers are not consecutive: {expected} expected, {found} found."),
        Parameters(("expected", expected), ("found", found)));

    /// <summary>Creates a validation refusal on a field.</summary>
    /// <param name="field">The field of the request.</param>
    /// <param name="message">The reason.</param>
    /// <returns>The exception (422).</returns>
    public static RequestValidationException Refuse(string field, string message) => RequestValidationException.ForField(field, message);

    private static Dictionary<string, object?> Parameters(params (string Key, object? Value)[] values) =>
        values.ToDictionary(v => v.Key, v => v.Value, StringComparer.Ordinal);
}
