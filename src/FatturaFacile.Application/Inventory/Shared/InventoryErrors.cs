// <copyright file="InventoryErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Inventory.Shared;

/// <summary>
/// The refusals of the inventory module. The code of each error is also the suffix of its translation key
/// "problems.{code}".
/// </summary>
public static class InventoryErrors
{
    /// <summary>
    /// The code of the refusal of a user that is not an inventory manager.
    /// </summary>
    public const string ManagerRequired = "inventory_manager_required";

    /// <summary>
    /// The code of the refusal of an adjustment decision.
    /// </summary>
    public const string AdjustmentDecisionDenied = "inventory_adjustment_decision_denied";

    /// <summary>
    /// The code of the refusal of a movement that needs more stock than is available.
    /// </summary>
    public const string InsufficientStock = "insufficient_stock";

    /// <summary>
    /// The code of the refusal of an adjustment line whose bin is not in the warehouse of the adjustment.
    /// </summary>
    public const string BinsOutsideWarehouse = "bins_outside_warehouse";

    /// <summary>
    /// The code of the refusal of ABC shares that do not satisfy 0 &lt; A &lt; B &lt;= 100.
    /// </summary>
    public const string InvalidAbcShares = "invalid_abc_shares";

    /// <summary>
    /// The code of the refusal of the inventory book export to a user without the permission.
    /// </summary>
    public const string BookExportDenied = "inventory_book_export_denied";

    /// <summary>
    /// The code of the refusal of an inventory book of a fiscal year that does not exist.
    /// </summary>
    public const string FiscalYearNotFound = "inventory_fiscal_year_not_found";

    /// <summary>
    /// The code of the refusal of an inventory book dated outside its fiscal year.
    /// </summary>
    public const string AsOfOutsideYear = "inventory_as_of_outside_year";

    /// <summary>
    /// The code of the refusal of an inventory book of a period that is not closed.
    /// </summary>
    public const string PeriodNotClosed = "inventory_period_not_closed";

    /// <summary>
    /// The code of the refusal to edit a carrier shared by every tenant.
    /// </summary>
    public const string CarrierShared = "inventory_carrier_shared";

    /// <summary>
    /// The code of the refusal to use a carrier that is not active.
    /// </summary>
    public const string CarrierInactive = "inventory_carrier_inactive";

    /// <summary>
    /// The code of the refusal to quote the rates of a carrier that offers none.
    /// </summary>
    public const string CarrierNoRates = "inventory_carrier_no_rates";

    /// <summary>
    /// The code of the refusal to call a carrier whose connection settings are incomplete.
    /// </summary>
    public const string CarrierCredentialMissing = "inventory_carrier_credential_missing";

    /// <summary>
    /// The code of the refusal to use a carrier whose driver is not available.
    /// </summary>
    public const string CarrierDriverUnavailable = "inventory_carrier_driver_unavailable";

    /// <summary>
    /// The code of the refusal to call a carrier that has no contract number.
    /// </summary>
    public const string CarrierContractMissing = "inventory_carrier_contract_missing";

    /// <summary>
    /// The code of the failure of a carrier that cannot be reached or refuses the login.
    /// </summary>
    public const string CarrierUnreachable = "inventory_carrier_unreachable";

    /// <summary>
    /// The code of the refusal to run a cycle count plan that is not active.
    /// </summary>
    public const string PlanInactive = "inventory_cycle_plan_inactive";

    /// <summary>
    /// The code of the refusal to run a cycle count plan whose previous count is still open.
    /// </summary>
    public const string PlanCountOpen = "inventory_cycle_plan_count_open";

    /// <summary>
    /// The code of the refusal to run a cycle count plan that has no item with stock in scope.
    /// </summary>
    public const string PlanNothingInScope = "inventory_cycle_plan_nothing_in_scope";

    /// <summary>
    /// The code of the refusal to delete a stock item that has stock or history.
    /// </summary>
    public const string ItemInUse = "inventory_item_in_use";

    /// <summary>
    /// The code of the refusal of a SKU another item already uses.
    /// </summary>
    public const string ItemSkuTaken = "inventory_item_sku_taken";

    /// <summary>
    /// The code of the refusal to print a barcode of a record that has no code.
    /// </summary>
    public const string NoCodeToPrint = "inventory_no_code_to_print";

    /// <summary>
    /// The error code of a refused block, quarantine or release of a lot.
    /// </summary>
    public const string LotBlockDenied = "inventory_lot_block_denied";

    /// <summary>
    /// The error code of a lot number that is already used by the same item.
    /// </summary>
    public const string LotNumberInUse = "inventory_lot_number_taken";

    /// <summary>
    /// The error code of a genealogy link that would make a lot its own ancestor.
    /// </summary>
    public const string LotCycle = "inventory_lot_cycle_detected";

    /// <summary>
    /// The error code of a transfer between bins that are not both in the warehouse of the transfer.
    /// </summary>
    public const string TransferBinsOutsideWarehouse = "inventory_transfer_bins_outside_warehouse";

    /// <summary>
    /// The error code of a movement of a lot that is restricted (quarantined, blocked, expired or recalled).
    /// </summary>
    public const string LotRestricted = "inventory_lot_restricted";

    /// <summary>
    /// The error code of a movement of a serial number that is restricted or scrapped.
    /// </summary>
    public const string SerialRestricted = "inventory_serial_restricted";

    /// <summary>
    /// The error code of a user that may not recall lots.
    /// </summary>
    public const string LotRecallDenied = "inventory_lot_recall_denied";

    /// <summary>
    /// The error code of a document that cannot be rendered as a PDF yet.
    /// </summary>
    public const string PdfUnavailable = "inventory_pdf_unavailable";

    /// <summary>
    /// Creates the refusal to run a cycle count plan that is not active.
    /// </summary>
    /// <returns>The error (422).</returns>
    public static BusinessRuleViolationException InactivePlan() =>
        new(PlanInactive, "An inactive cycle count plan cannot be run.");

    /// <summary>
    /// Creates the refusal to run a cycle count plan whose previous count is still open.
    /// </summary>
    /// <param name="number">The number of the open count.</param>
    /// <returns>The error (422).</returns>
    public static BusinessRuleViolationException PlanCountStillOpen(string number) =>
        new(
            PlanCountOpen,
            string.Format(CultureInfo.InvariantCulture, "The previous count {0} of this plan is still open.", number),
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["number"] = number });

    /// <summary>
    /// Creates the refusal to run a cycle count plan that has no item with stock in scope.
    /// </summary>
    /// <returns>The error (422).</returns>
    public static BusinessRuleViolationException NothingInScope() =>
        new(PlanNothingInScope, "No item of this plan has stock in its warehouse: run the ABC classification first, or widen the plan.");

    /// <summary>
    /// Creates the refusal to delete a stock item that has stock or history.
    /// </summary>
    /// <returns>The error (422).</returns>
    public static BusinessRuleViolationException ItemHasHistory() =>
        new(ItemInUse, "This stock item has stock or movements and cannot be deleted: deactivate it instead.");

    /// <summary>
    /// Creates the refusal of a SKU another stock item already uses.
    /// </summary>
    /// <returns>The error (422).</returns>
    public static FieldRuleViolationException SkuTaken() =>
        new(ItemSkuTaken, "sku", "The sku has already been taken.");

    /// <summary>
    /// Creates the refusal to print the barcode of a record that has no code.
    /// </summary>
    /// <param name="target">The kind of record.</param>
    /// <returns>The error (422).</returns>
    public static BusinessRuleViolationException NoCode(string target) =>
        new(
            NoCodeToPrint,
            string.Format(CultureInfo.InvariantCulture, "There is no code to print for this {0}.", target),
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["target"] = target });

    /// <summary>
    /// Creates the refusal of an export of the inventory book to a user without the "inventory.book.export" permission.
    /// </summary>
    /// <returns>The error (403).</returns>
    public static ForbiddenAccessException BookExportNotAllowed() =>
        new(BookExportDenied, "This action is unauthorized.");

    /// <summary>
    /// Creates the refusal of an inventory book of a fiscal year the tenant does not have.
    /// </summary>
    /// <param name="year">The year.</param>
    /// <returns>The error (422).</returns>
    public static FieldRuleViolationException YearNotFound(int year) =>
        new(
            FiscalYearNotFound,
            "year",
            string.Format(CultureInfo.InvariantCulture, "Fiscal year {0} not found.", year),
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["year"] = year.ToString(CultureInfo.InvariantCulture) });

    /// <summary>
    /// Creates the refusal of a valuation date outside the fiscal year of the inventory book.
    /// </summary>
    /// <param name="year">The year.</param>
    /// <param name="start">The first day of the fiscal year.</param>
    /// <param name="end">The last day of the fiscal year.</param>
    /// <returns>The error (422).</returns>
    public static FieldRuleViolationException DateOutsideYear(int year, DateOnly start, DateOnly end) =>
        new(
            AsOfOutsideYear,
            "as_of",
            string.Format(CultureInfo.InvariantCulture, "The as_of date must fall within fiscal year {0} ({1:yyyy-MM-dd} - {2:yyyy-MM-dd}).", year, start, end),
            new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["year"] = year.ToString(CultureInfo.InvariantCulture),
                ["start"] = start.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                ["end"] = end.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            });

    /// <summary>
    /// Creates the refusal of an inventory book whose period is not closed although a closed one was required.
    /// </summary>
    /// <param name="date">The valuation date.</param>
    /// <returns>The error (409).</returns>
    public static ConflictException NotClosed(DateOnly date) =>
        new(
            PeriodNotClosed,
            string.Format(CultureInfo.InvariantCulture, "The period containing {0:yyyy-MM-dd} is not closed yet.", date),
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["date"] = date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) });

    /// <summary>
    /// Creates the refusal to edit a carrier that every tenant shares.
    /// </summary>
    /// <returns>The error (422).</returns>
    public static BusinessRuleViolationException SharedCarrier() =>
        new(CarrierShared, "A shared carrier cannot be edited.");

    /// <summary>
    /// Creates the refusal to use a carrier that is not active.
    /// </summary>
    /// <param name="code">The code of the carrier.</param>
    /// <returns>The error (422).</returns>
    public static BusinessRuleViolationException InactiveCarrier(string code) =>
        new(
            CarrierInactive,
            string.Format(CultureInfo.InvariantCulture, "Carrier [{0}] is not active.", code),
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["code"] = code });

    /// <summary>
    /// Creates the refusal to quote the rates of a carrier whose driver has no rating API.
    /// </summary>
    /// <param name="code">The code of the carrier.</param>
    /// <returns>The error (422).</returns>
    public static BusinessRuleViolationException NoRates(string code) =>
        new(
            CarrierNoRates,
            string.Format(CultureInfo.InvariantCulture, "Carrier [{0}] does not offer rates.", code),
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["code"] = code });

    /// <summary>
    /// Creates the refusal to call a carrier whose connection settings lack a required key.
    /// </summary>
    /// <param name="code">The code of the carrier.</param>
    /// <param name="key">The missing key.</param>
    /// <returns>The error (422).</returns>
    public static BusinessRuleViolationException MissingCredential(string code, string key) =>
        new(
            CarrierCredentialMissing,
            string.Format(CultureInfo.InvariantCulture, "Carrier [{0}] has no [{1}] in its credentials.", code, key),
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["code"] = code, ["key"] = key });

    /// <summary>
    /// Creates the refusal to use a carrier whose driver is not available.
    /// </summary>
    /// <param name="driver">The driver code.</param>
    /// <returns>The error (422).</returns>
    public static BusinessRuleViolationException DriverUnavailable(string driver) =>
        new(
            CarrierDriverUnavailable,
            string.Format(CultureInfo.InvariantCulture, "Carrier driver [{0}] is not available.", driver),
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["driver"] = driver });

    /// <summary>
    /// Creates the refusal to call a carrier that has no contract number, which its API needs as account.
    /// </summary>
    /// <param name="code">The code of the carrier.</param>
    /// <param name="brand">The name of the carrier.</param>
    /// <returns>The error (422).</returns>
    public static BusinessRuleViolationException MissingContract(string code, string brand) =>
        new(
            CarrierContractMissing,
            string.Format(CultureInfo.InvariantCulture, "Carrier [{0}] has no contract number, which {1} needs as account.", code, brand),
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["code"] = code, ["brand"] = brand });

    /// <summary>
    /// Creates the failure of a carrier that cannot be reached or refuses the stored credentials.
    /// </summary>
    /// <param name="code">The code of the carrier.</param>
    /// <returns>The error (502).</returns>
    public static UpstreamFailureException CarrierDown(string code) =>
        new(
            CarrierUnreachable,
            string.Format(CultureInfo.InvariantCulture, "Carrier [{0}] cannot be reached or refused the credentials.", code),
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["code"] = code });

    /// <summary>
    /// Creates the refusal of a user that is not an inventory manager (owner or admin of the tenant).
    /// </summary>
    /// <returns>The error (403).</returns>
    public static ForbiddenAccessException NotManager() =>
        new(ManagerRequired, "This action needs the owner or admin role of the tenant.");

    /// <summary>
    /// Creates the refusal of an approval or a rejection the user is not allowed to take: the adjustment is not waiting for
    /// approval, the user is not a manager, or the user created the adjustment (segregation of duties).
    /// </summary>
    /// <returns>The error (403).</returns>
    public static ForbiddenAccessException AdjustmentDecisionNotAllowed() =>
        new(AdjustmentDecisionDenied, "This action is unauthorized.");

    /// <summary>
    /// Creates the refusal of a movement that needs more stock than a bin has available.
    /// </summary>
    /// <param name="binBarcode">The barcode of the bin.</param>
    /// <param name="required">The quantity needed.</param>
    /// <param name="available">The quantity available.</param>
    /// <param name="field">The field the error is reported on.</param>
    /// <returns>The error (422).</returns>
    public static FieldRuleViolationException NotEnoughStock(string binBarcode, decimal required, decimal available, string field = "lines") =>
        new(
            InsufficientStock,
            field,
            string.Format(CultureInfo.InvariantCulture, "Insufficient available stock in bin [{0}]. Required: {1:0.0000}, Available: {2:0.0000}.", binBarcode, required, available),
            new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["bin"] = binBarcode,
                ["required"] = required.ToString("0.0000", CultureInfo.InvariantCulture),
                ["available"] = available.ToString("0.0000", CultureInfo.InvariantCulture),
            });

    /// <summary>
    /// Creates the refusal of adjustment lines that name a bin outside the warehouse of the adjustment.
    /// </summary>
    /// <returns>The error (422).</returns>
    public static FieldRuleViolationException BinOutsideWarehouse() =>
        new(BinsOutsideWarehouse, "lines", "Every adjustment line must name a bin of the adjustment warehouse.");

    /// <summary>
    /// Creates the refusal of ABC shares that do not satisfy 0 &lt; A &lt; B &lt;= 100.
    /// </summary>
    /// <returns>The error (422).</returns>
    public static FieldRuleViolationException AbcSharesInvalid() =>
        new(InvalidAbcShares, "a_share", "The ABC shares must satisfy 0 < A share < B share <= 100.");

    /// <summary>
    /// Builds the error of a user that may not block, quarantine or release lots.
    /// </summary>
    /// <returns>The exception (HTTP 403).</returns>
    public static ForbiddenAccessException LotBlockNotAllowed() =>
        new(LotBlockDenied, "Forbidden");

    /// <summary>
    /// Builds the error of a lot number that the item already uses.
    /// </summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException LotNumberTaken() =>
        new(LotNumberInUse, "lot_number", "The lot number has already been taken for this item.");

    /// <summary>
    /// Builds the error of a genealogy link that would close a loop.
    /// </summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException LotLoop() =>
        new(LotCycle, "A lot cannot be a component of itself, directly or through other lots.");

    /// <summary>
    /// Builds the error of a transfer whose bins are not both in the warehouse of the transfer.
    /// </summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException TransferBinsOutside() =>
        new(TransferBinsOutsideWarehouse, "destination_bin_id", "Both bins must belong to the given warehouse: use a transfer order to move stock between warehouses.");

    /// <summary>
    /// Builds the error of a movement of a restricted lot.
    /// </summary>
    /// <param name="lotNumber">The lot number.</param>
    /// <param name="status">The effective compliance status of the lot.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException RestrictedLot(string lotNumber, string status) =>
        new(
            LotRestricted,
            string.Format(CultureInfo.InvariantCulture, "Lot {0} is {1} and cannot be used for internal_transfer.", lotNumber, status),
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["lot"] = lotNumber, ["status"] = status });

    /// <summary>
    /// Builds the error of a movement of a restricted serial number.
    /// </summary>
    /// <param name="serialNumber">The serial number.</param>
    /// <param name="status">The status that restricts it.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException RestrictedSerial(string serialNumber, string status) =>
        new(
            SerialRestricted,
            string.Format(CultureInfo.InvariantCulture, "Serial {0} is {1} and cannot be used for internal_transfer.", serialNumber, status),
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["serial"] = serialNumber, ["status"] = status });

    /// <summary>
    /// Builds the error of a user that may not recall lots.
    /// </summary>
    /// <returns>The exception (HTTP 403).</returns>
    public static ForbiddenAccessException LotRecallNotAllowed() =>
        new(LotRecallDenied, "Forbidden");

    /// <summary>
    /// Builds the error of a PDF output that this build cannot render.
    /// </summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException PdfNotAvailable() =>
        new(PdfUnavailable, "format", "The PDF output is not available for this document: request another format.");
}
