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

    /// <summary>A LIPE communication that does not exist.</summary>
    public const string LipeNotFound = CodePrefix + "lipe_not_found";

    /// <summary>A transmitted communication is never replaced.</summary>
    public const string LipeAlreadyTransmitted = CodePrefix + "lipe_already_transmitted";

    /// <summary>The settlements do not cover the quarter.</summary>
    public const string LipeIncompletePeriods = CodePrefix + "lipe_incomplete_periods";

    /// <summary>The company has no 11 digit Partita IVA.</summary>
    public const string LipeVatNumberMissing = CodePrefix + "lipe_vat_number_missing";

    /// <summary>The status does not allow a signature.</summary>
    public const string LipeNotSignableCode = CodePrefix + "lipe_not_signable";

    /// <summary>The signature does not verify.</summary>
    public const string LipeSignatureInvalidCode = CodePrefix + "lipe_signature_invalid";

    /// <summary>The file is not ready for transmission.</summary>
    public const string LipeNotReadyCode = CodePrefix + "lipe_not_ready";

    /// <summary>The year was not calculated.</summary>
    public const string AnnualNotFound = CodePrefix + "annual_not_found";

    /// <summary>The year is finalized.</summary>
    public const string AnnualAlreadyFinalized = CodePrefix + "annual_already_finalized";

    /// <summary>The year does not reconcile.</summary>
    public const string AnnualNotReconciledCode = CodePrefix + "annual_not_reconciled";

    /// <summary>The deductible operations exceed the total.</summary>
    public const string ProRataOperationsInconsistent = CodePrefix + "pro_rata_operations_inconsistent";

    /// <summary>The pro-rata of the year is definitive.</summary>
    public const string ProRataYearClosed = CodePrefix + "pro_rata_year_closed";

    /// <summary>Problem code: takings must be positive.</summary>
    public const string TakingsMustBePositiveCode = CodePrefix + "takings_must_be_positive";

    /// <summary>Problem code: purchase basis negative.</summary>
    public const string PurchaseBasisNegativeCode = CodePrefix + "purchase_basis_negative";

    /// <summary>Problem code: purchase basis empty.</summary>
    public const string PurchaseBasisEmptyCode = CodePrefix + "purchase_basis_empty";

    /// <summary>Problem code: section not receipts.</summary>
    public const string SectionNotReceipts = CodePrefix + "section_not_receipts";

    /// <summary>Problem code: section not goods register.</summary>
    public const string SectionNotGoodsRegister = CodePrefix + "section_not_goods_register";

    /// <summary>Problem code: goods insufficient balance.</summary>
    public const string GoodsInsufficientBalance = CodePrefix + "goods_insufficient_balance";

    /// <summary>Problem code: declaration not found.</summary>
    public const string DeclarationNotFound = CodePrefix + "declaration_not_found";

    /// <summary>Problem code: declaration already revoked.</summary>
    public const string DeclarationAlreadyRevoked = CodePrefix + "declaration_already_revoked";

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

    /// <summary>The LIPE communication does not exist.</summary>
    /// <returns>The refusal (404).</returns>
    public static EntityNotFoundException LipeMissing() => new(LipeNotFound, "The communication does not exist.", parameters: null);

    /// <summary>The communication of the quarter was transmitted.</summary>
    /// <param name="year">The year.</param>
    /// <param name="quarter">The quarter.</param>
    /// <returns>The refusal (409).</returns>
    public static ConflictException LipeTransmitted(int year, int quarter) => new(
        LipeAlreadyTransmitted,
        string.Create(System.Globalization.CultureInfo.InvariantCulture, $"The LIPE of quarter {quarter} of {year} was already transmitted."),
        Parameters(("year", year), ("quarter", quarter)));

    /// <summary>The quarter is not completely settled.</summary>
    /// <param name="year">The year.</param>
    /// <param name="quarter">The quarter.</param>
    /// <param name="missing">The missing months.</param>
    /// <returns>The refusal (422).</returns>
    public static BusinessRuleViolationException LipeIncomplete(int year, int quarter, string missing) => new(
        LipeIncompletePeriods,
        string.Create(System.Globalization.CultureInfo.InvariantCulture, $"The settlements of quarter {quarter} of {year} are not complete (missing months: {missing})."),
        Parameters(("year", year), ("quarter", quarter), ("missing", missing)));

    /// <summary>The company has no Italian VAT number.</summary>
    /// <returns>The refusal (422).</returns>
    public static BusinessRuleViolationException LipeVatNumber() => new(LipeVatNumberMissing, "The Italian VAT number (11 digits) of the company is missing.");

    /// <summary>The status does not allow a signature.</summary>
    /// <param name="status">The status.</param>
    /// <returns>The refusal (422).</returns>
    public static BusinessRuleViolationException LipeNotSignable(string status) =>
        new(LipeNotSignableCode, $"A communication in status {status} cannot be signed.", Parameters(("status", status)));

    /// <summary>The signature does not verify.</summary>
    /// <returns>The refusal (422).</returns>
    public static BusinessRuleViolationException LipeSignatureInvalid() => new(LipeSignatureInvalidCode, "The signature does not match the file or the certificate.");

    /// <summary>The communication cannot move to the requested state.</summary>
    /// <param name="problems">The comma separated problems.</param>
    /// <returns>The refusal (422).</returns>
    public static BusinessRuleViolationException LipeNotReady(string problems) =>
        new(LipeNotReadyCode, $"The communication is not ready for transmission: {problems}.", Parameters(("problems", problems)));

    /// <summary>The annual VAT of the year was not calculated.</summary>
    /// <param name="year">The year.</param>
    /// <returns>The refusal (404).</returns>
    public static EntityNotFoundException AnnualMissing(int year) => new(
        AnnualNotFound,
        string.Create(System.Globalization.CultureInfo.InvariantCulture, $"The annual VAT of {year} was not calculated yet."),
        Parameters(("year", year)));

    /// <summary>The annual VAT of the year is finalized.</summary>
    /// <param name="year">The year.</param>
    /// <returns>The refusal (409).</returns>
    public static ConflictException AnnualFinalized(int year) => new(
        AnnualAlreadyFinalized,
        string.Create(System.Globalization.CultureInfo.InvariantCulture, $"The annual VAT of {year} is already finalized."),
        Parameters(("year", year)));

    /// <summary>The annual VAT does not reconcile with the ledger.</summary>
    /// <param name="year">The year.</param>
    /// <param name="difference">The difference.</param>
    /// <returns>The refusal (422).</returns>
    public static BusinessRuleViolationException AnnualNotReconciled(int year, decimal difference)
    {
        var text = ItalianVatMoney.Text(difference);
        return new BusinessRuleViolationException(
            AnnualNotReconciledCode,
            string.Create(System.Globalization.CultureInfo.InvariantCulture, $"The annual VAT of {year} does not reconcile with the ledger (difference {text})."),
            Parameters(("year", year), ("difference", text)));
    }

    /// <summary>The operations of the pro-rata are inconsistent.</summary>
    /// <returns>The refusal (422).</returns>
    public static BusinessRuleViolationException ProRataInconsistent() =>
        new(ProRataOperationsInconsistent, "The operations that give the right to deduct cannot exceed the total operations.");

    /// <summary>The pro-rata of the year is definitive.</summary>
    /// <param name="year">The year.</param>
    /// <returns>The refusal (409).</returns>
    public static ConflictException ProRataClosed(int year) => new(
        ProRataYearClosed,
        string.Create(System.Globalization.CultureInfo.InvariantCulture, $"The pro-rata of {year} is already definitive."),
        Parameters(("year", year)));

    /// <summary>Creates the refusal "takings must be positive".</summary>
    /// <returns>The violation (422).</returns>
    public static BusinessRuleViolationException TakingsNotPositive() => new(TakingsMustBePositiveCode, "The takings must be greater than zero.");

    /// <summary>Creates the refusal "purchase basis negative".</summary>
    /// <returns>The violation (422).</returns>
    public static BusinessRuleViolationException PurchaseBasisNegative() => new(PurchaseBasisNegativeCode, "The purchases of the ventilation cannot be negative.");

    /// <summary>Creates the refusal "purchase basis empty".</summary>
    /// <returns>The violation (422).</returns>
    public static BusinessRuleViolationException PurchaseBasisEmpty() => new(PurchaseBasisEmptyCode, "The ventilation needs purchases of goods for resale in the period.");

    /// <summary>Creates the refusal of a sectional of the wrong register.</summary>
    /// <param name="registerType">The expected register: receipts or third-party goods.</param>
    /// <returns>The violation (422).</returns>
    public static BusinessRuleViolationException WrongRegister(string registerType) =>
        string.Equals(registerType, Domain.ItalianVat.ItalianVatVocabulary.Receipts, StringComparison.Ordinal)
            ? new(SectionNotReceipts, "The sectional is not a daily receipts register.")
            : new(SectionNotGoodsRegister, "The sectional is not a goods register.");

    /// <summary>Creates the refusal of goods leaving the custody beyond what is held.</summary>
    /// <param name="held">The quantity held.</param>
    /// <param name="requested">The quantity requested.</param>
    /// <returns>The violation (422).</returns>
    public static BusinessRuleViolationException GoodsInsufficient(decimal held, decimal requested)
    {
        var heldText = ItalianVatMoney.Text(held);
        var requestedText = ItalianVatMoney.Text(requested);
        return new BusinessRuleViolationException(
            GoodsInsufficientBalance,
            $"Only {heldText} are held for this third party, {requestedText} requested.",
            Parameters(("held", heldText), ("requested", requestedText)));
    }

    /// <summary>Creates the refusal of an unknown declaration of intent.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException DeclarationMissing() => new(DeclarationNotFound, "The declaration of intent does not exist.", parameters: null);

    /// <summary>Creates the refusal of a second revocation.</summary>
    /// <param name="protocol">The protocol number of the declaration.</param>
    /// <returns>The conflict.</returns>
    public static ConflictException AlreadyRevoked(string protocol) =>
        new(DeclarationAlreadyRevoked, $"Declaration of intent {protocol} is already revoked.", Parameters(("protocol", protocol)));

    /// <summary>Creates a validation refusal on a field.</summary>
    /// <param name="field">The field of the request.</param>
    /// <param name="message">The reason.</param>
    /// <returns>The exception (422).</returns>
    public static RequestValidationException Refuse(string field, string message) => RequestValidationException.ForField(field, message);

    private static Dictionary<string, object?> Parameters(params (string Key, object? Value)[] values) =>
        values.ToDictionary(v => v.Key, v => v.Value, StringComparer.Ordinal);
}
