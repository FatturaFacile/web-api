// <copyright file="CustomsErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Customs;

/// <summary>The business errors of customs.</summary>
public static class CustomsErrors
{
    /// <summary>The declaration does not exist in the company.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException DeclarationNotFound() =>
        new("customs_declaration_not_found", "The customs declaration does not exist.", parameters: null);

    /// <summary>The dossier does not exist in the company.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException DossierNotFound() =>
        new("customs_dossier_not_found", "The dossier does not exist.", parameters: null);

    /// <summary>The shipment request does not exist in the company.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException ShipmentRequestNotFound() =>
        new("customs_shipment_request_not_found", "The shipment request does not exist.", parameters: null);

    /// <summary>A request is answered once.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException ShipmentRequestAnswered() =>
        new("customs_shipment_request_answered", "The shipment request has already been answered.");

    /// <summary>The deliveries are more than the packages.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException DeliveriesExceedPackages() =>
        new("customs_deliveries_exceed_packages", "The deliveries exceed the packages of the dossier.");

    /// <summary>Assessment decisions are in Swiss francs.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException DossierNotInFrancs() =>
        new("customs_dossier_not_in_chf", "Assessment decisions are in CHF: the dossier is not.");

    /// <summary>There is no revenue left to bill.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException NothingToBill() =>
        new("customs_nothing_to_bill", "The dossier has no revenue left to bill.");

    /// <summary>A revenue without VAT rate cannot be billed.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException RevenueWithoutTaxRate() =>
        new("customs_revenue_without_tax_rate", "Every revenue line needs its tax rate before it is billed.");

    /// <summary>Costs and results are for finance and the customs desk.</summary>
    /// <returns>The exception to throw.</returns>
    public static ForbiddenAccessException ProfitabilityForbidden() =>
        new("customs_profitability_forbidden", "You may not see the costs and results of a dossier.");

    /// <summary>The line to copy does not exist in the company.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException ItemNotFound() =>
        new("customs_item_not_found", "The customs declaration line does not exist.", parameters: null);

    /// <summary>The code does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException MasterRecordNotFound() =>
        new("customs_master_record_not_found", "The customs code does not exist.", parameters: null);

    /// <summary>The code table does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException MasterTypeNotFound() =>
        new("customs_master_type_not_found", "The customs code table does not exist.", parameters: null);

    /// <summary>A generic code is shared by every company.</summary>
    /// <returns>The exception to throw.</returns>
    public static ForbiddenAccessException GenericRecordReadOnly() =>
        new("customs_master_record_generic", "A generic customs code is read-only.");

    /// <summary>The declaration is past the point where its content can change.</summary>
    /// <param name="status">The status of the declaration.</param>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException DeclarationLocked(string status) =>
        new(
            "customs_declaration_locked",
            $"A declaration in status {status} cannot be changed.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = status });

    /// <summary>A declaration sent to customs cannot be deleted.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException DeclarationSubmitted() =>
        new("customs_declaration_submitted", "A declaration sent to customs cannot be deleted.");

    /// <summary>Transit has no e-dec message.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException NoEdecMessageForTransit() =>
        new("customs_transit_without_edec", "e-dec carries import and export declarations only: transit has no e-dec message.");

    /// <summary>Only a validated declaration can be sent.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException DeclarationNotValidated() =>
        new("customs_declaration_not_validated", "Only a validated declaration can be submitted.");

    /// <summary>A declaration at customs is annulled there.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException DeclarationNotCancellable() =>
        new("customs_declaration_not_cancellable", "A submitted declaration is corrected or annulled at customs, not here.");

    /// <summary>The declaration is not in transit.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException NoTransitDocument() =>
        new("customs_no_transit_document", "The declaration has no T1 or T2 transit document.");

    /// <summary>The e-dec channel cannot transmit.</summary>
    /// <returns>The exception to throw.</returns>
    public static UpstreamFailureException ChannelUnavailable() =>
        new("customs_channel_unavailable", "Live transmission to BAZG is not available on this installation.");

    /// <summary>The decision does not exist in the company.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException AssessmentNotFound() =>
        new("customs_assessment_not_found", "The assessment decision does not exist.", parameters: null);

    /// <summary>The decision has no such file.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException AssessmentFileNotFound() =>
        new("customs_assessment_file_not_found", "The assessment decision has no such file.", parameters: null);

    /// <summary>The file is not an assessment decision.</summary>
    /// <param name="reason">What is wrong.</param>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException AssessmentUnreadable(string reason) =>
        new(
            "customs_assessment_unreadable",
            reason,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["reason"] = reason });

    /// <summary>What is in the archive is never rewritten.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException ArchiveConflict() =>
        new("customs_archive_conflict", "The archive already holds different content for this decision.");

    /// <summary>The ledger is for finance.</summary>
    /// <returns>The exception to throw.</returns>
    public static ForbiddenAccessException LedgerForbidden() =>
        new("customs_ledger_forbidden", "Only finance may post to or reconcile the ledger.");

    /// <summary>Exports raise no charge.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException ExportNotPostable() =>
        new("customs_export_not_postable", "An export decision raises no duty or import VAT to post.");

    /// <summary>The signature does not verify.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException SignatureInvalid() =>
        new("customs_signature_invalid", "A decision whose signature does not verify cannot be posted.");

    /// <summary>The archived file changed.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException ArchiveAltered() =>
        new("customs_archive_altered", "The archived file of the decision does not match its hash.");

    /// <summary>The ledger is not in Swiss francs.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException LedgerNotInFrancs() =>
        new("customs_ledger_not_in_chf", "Swiss assessment decisions are in CHF: the accounting currency of the company is not.");

    /// <summary>No customs payable account.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException PayableAccountMissing() =>
        new("customs_payable_account_missing", "The customs payable account is not configured in the customs settings.");

    /// <summary>No duty expense account.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException DutyAccountMissing() =>
        new("customs_duty_account_missing", "The duty expense account is not configured in the customs settings.");

    /// <summary>The import VAT account is not read by the VAT return.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException ImportVatAccountInvalid() =>
        new("customs_import_vat_account_invalid", "The import VAT account must be an input VAT account of the VAT settings.");

    /// <summary>A later version is in the ledger.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException NewerVersionPosted() =>
        new("customs_newer_version_posted", "A later version of this decision is already posted.");

    /// <summary>The goods items contradict the total.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException VatDoesNotAddUp() =>
        new("customs_vat_does_not_add_up", "The VAT of the goods items does not add up to the total of the decision.");

    /// <summary>The link does not open the shipments.</summary>
    /// <returns>The exception to throw.</returns>
    public static ForbiddenAccessException PortalLinkForbidden() =>
        new("customs_portal_forbidden", "This link does not open the shipments of the portal.");

    /// <summary>The tariff grid does not exist in the company.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException TariffGridNotFound() =>
        new("customs_tariff_grid_not_found", "The tariff grid does not exist.", parameters: null);

    /// <summary>The grid has no such rate.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException TariffRateNotFound() =>
        new("customs_tariff_rate_not_found", "The tariff grid has no such rate.", parameters: null);

    /// <summary>The import bill does not exist in the company.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException ImportBillNotFound() =>
        new("customs_import_bill_not_found", "The import customs bill does not exist.", parameters: null);

    /// <summary>A bill is posted in the accounting currency only.</summary>
    /// <param name="currency">The currency of the bill.</param>
    /// <param name="accounting">The accounting currency.</param>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException ImportBillNotInAccountingCurrency(string currency, string accounting) =>
        new(
            "customs_import_bill_currency",
            $"The bill is in {currency}: the accounting currency of the company is {accounting}.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["currency"] = currency, ["accounting"] = accounting });

    /// <summary>There is no amount to post.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException ImportBillNothingToPost() =>
        new("customs_import_bill_nothing_to_post", "The bill holds neither duty nor import VAT to post.");

    /// <summary>The quote does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException QuoteNotFound() =>
        new("customs_quote_not_found", "The quote does not exist.", parameters: null);

    /// <summary>The consolidation does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException ConsolidationNotFound() =>
        new("customs_consolidation_not_found", "The consolidation does not exist.", parameters: null);

    /// <summary>The origin certificate does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException CertificateNotFound() =>
        new("customs_certificate_not_found", "The origin certificate does not exist.", parameters: null);

    /// <summary>No tariff grid of this service and currency is valid today.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException NoValidTariffGrid() =>
        new("customs_no_valid_tariff_grid", "No tariff grid of this service and currency is valid today.");

    /// <summary>The tariff grid has no rate for this weight, volume and destination.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException NoTariffRate() =>
        new("customs_no_tariff_rate", "The tariff grid has no rate for this weight, volume and destination.");

    /// <summary>The quote has already been answered.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException QuoteAnswered() =>
        new("customs_quote_answered", "The quote has already been answered.");

    /// <summary>The freight of this consolidation has already been shared out.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException ConsolidationAllocated() =>
        new("customs_consolidation_allocated", "The freight of this consolidation has already been shared out.");

    /// <summary>The dossiers of the consolidation have no weight to share the freight by.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException ConsolidationWithoutWeight() =>
        new("customs_consolidation_no_weight", "The dossiers of the consolidation have no weight to share the freight by.");

    /// <summary>A dossier of the consolidation is in another currency.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException ConsolidationCurrencyMismatch() =>
        new("customs_consolidation_currency", "A dossier of the consolidation is in another currency.");

    /// <summary>No free trade agreement covers this destination.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException NoTradeAgreement() =>
        new("customs_no_trade_agreement", "No free trade agreement covers this destination.");

    /// <summary>The invoice has no line marked as preferential origin.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException NoPreferentialLines() =>
        new("customs_no_preferential_lines", "The invoice has no line marked as preferential origin.");

    /// <summary>A rule of the origin certificates was broken.</summary>
    /// <param name="agreement">The agreement.</param>
    /// <param name="type">The type.</param>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException CertificateTypeNotProvided(string agreement, string type) =>
        new(
            "customs_certificate_type_not_provided",
            $"The agreement {agreement} does not provide the {type} certificate.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["agreement"] = agreement, ["type"] = type });

    /// <summary>A rule of the origin certificates was broken.</summary>
    /// <param name="lines">The lines.</param>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException TariffCodeMissing(string lines) =>
        new(
            "customs_tariff_code_missing",
            $"These lines have no tariff code: {lines}.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["lines"] = lines });

    /// <summary>A rule of the origin certificates was broken.</summary>
    /// <param name="type">The type.</param>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException CertificateExists(string type) =>
        new(
            "customs_certificate_exists",
            $"A valid {type} certificate of this invoice already exists: replace or cancel it first.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["type"] = type });

    /// <summary>A rule of the origin certificates was broken.</summary>
    /// <param name="status">The status.</param>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException CertificateNotValid(string status) =>
        new(
            "customs_certificate_not_valid",
            $"The certificate is {status}: only a valid certificate can be cancelled or replaced.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = status });

    /// <summary>A request names a record that does not exist.</summary>
    /// <param name="field">The field.</param>
    /// <returns>The exception to throw.</returns>
    public static RequestValidationException InvalidReference(string field)
    {
        ArgumentNullException.ThrowIfNull(field);
        return RequestValidationException.ForField(field, "The selected " + field.Replace('_', ' ') + " is invalid.");
    }
}
