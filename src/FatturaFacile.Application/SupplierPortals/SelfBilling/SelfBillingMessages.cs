// <copyright file="SelfBillingMessages.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>The English text of each broken rule, used when no translation is seeded.</summary>
internal static class SelfBillingMessages
{
    /// <summary>The text of AcceptanceRequired.</summary>
    internal const string AcceptanceRequired = "The acceptance of the supplier (signed document or electronic acceptance) must be on file before approval.";

    /// <summary>The text of AgreementHasRuns.</summary>
    internal const string AgreementHasRuns = "The agreement has runs and cannot be deleted.";

    /// <summary>The text of AgreementNotActive.</summary>
    internal const string AgreementNotActive = "The agreement is {status}: only an active agreement can bill.";

    /// <summary>The text of AgreementNumberTaken.</summary>
    internal const string AgreementNumberTaken = "This agreement number is already used.";

    /// <summary>The text of AgreementOutsideValidity.</summary>
    internal const string AgreementOutsideValidity = "The agreement is not valid on this date.";

    /// <summary>The text of AgreementOverlap.</summary>
    internal const string AgreementOverlap = "The supplier already has an agreement for the same source type in this period.";

    /// <summary>The text of AlreadyAccepted.</summary>
    internal const string AlreadyAccepted = "The agreement was already accepted.";

    /// <summary>The text of ArtifactMissing.</summary>
    internal const string ArtifactMissing = "The files of the run are missing: generate the run again.";

    /// <summary>The text of CancelAfterSdi.</summary>
    internal const string CancelAfterSdi = "An invoice received by SDI cannot be cancelled here: issue a credit note to correct it.";

    /// <summary>The text of DateBeforeSeriesYear.</summary>
    internal const string DateBeforeSeriesYear = "The document date is earlier than the year {year} of the numbering series.";

    /// <summary>The text of MakerChecker.</summary>
    internal const string MakerChecker = "The author or the submitter of an agreement cannot approve or reject it.";

    /// <summary>The text of NoBillableSources.</summary>
    internal const string NoBillableSources = "There is nothing to bill: no approved, unbilled source in the period.";

    /// <summary>The text of NumberTooLong.</summary>
    internal const string NumberTooLong = "The document number would be longer than {max} characters: shorten the series prefix.";

    /// <summary>The text of PartyDataMissing.</summary>
    internal const string PartyDataMissing = "Master data missing for {party}: {field}.";

    /// <summary>The text of PeriodInvalid.</summary>
    internal const string PeriodInvalid = "The start of the period is after its end.";

    /// <summary>The text of PeriodTooLong.</summary>
    internal const string PeriodTooLong = "The period cannot be longer than {days} days.";

    /// <summary>The text of RunAlreadyCancelled.</summary>
    internal const string RunAlreadyCancelled = "The run is already cancelled.";

    /// <summary>The text of RunStatusInvalid.</summary>
    internal const string RunStatusInvalid = "The run is {status}, it must be {expected} for this step.";

    /// <summary>The text of SdiOutcomeNotApplicable.</summary>
    internal const string SdiOutcomeNotApplicable = "The SDI outcome applies to issued Italian documents only.";

    /// <summary>The text of SdiTransmissionFailed.</summary>
    internal const string SdiTransmissionFailed = "The SDI channel did not accept the file: {error}";

    /// <summary>The text of SdiTransmissionPending.</summary>
    internal const string SdiTransmissionPending = "The file is already being sent to SDI.";

    /// <summary>The text of SeriesPrefixTaken.</summary>
    internal const string SeriesPrefixTaken = "This numbering prefix is already used by another agreement.";

    /// <summary>The text of SignedInFuture.</summary>
    internal const string SignedInFuture = "The signing date cannot be in the future.";

    /// <summary>The text of SourceAlreadyBilled.</summary>
    internal const string SourceAlreadyBilled = "At least one of the sources was already billed by another run.";

    /// <summary>The text of SupplierCountryMismatch.</summary>
    internal const string SupplierCountryMismatch = "An agreement under {regime} needs a supplier located in {regime}, this one is in {country}.";

    /// <summary>The text of TransitionInvalid.</summary>
    internal const string TransitionInvalid = "An agreement cannot go from {from} to {to}.";

    /// <summary>The text of VatNatureMissing.</summary>
    internal const string VatNatureMissing = "A line without VAT needs its VAT nature (line {line}).";

    /// <summary>The text of VatRateNotConfigured.</summary>
    internal const string VatRateNotConfigured = "The VAT rate {rate} % of {reference} is not among the rates configured for the company.";

    /// <summary>The text of XmlInvalid.</summary>
    internal const string XmlInvalid = "The invoice file does not pass the FatturaPA schema: {errors}";
}
