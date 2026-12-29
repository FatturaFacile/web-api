// <copyright file="BondedWarehouseErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// Factory methods for the bonded warehouse errors.
/// </summary>
public static class BondedWarehouseErrors
{
    /// <summary>The authorization does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException AuthorizationNotFound() =>
        new("authorization_not_found", "Warehouse authorization not found.", parameters: null);

    /// <summary>The MRN lot does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException LotNotFound() => new("bonded_lot_not_found", "MRN lot not found.", parameters: null);

    /// <summary>The proposal does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException ProposalNotFound() =>
        new("mrn_proposal_not_found", "MRN lot proposal not found.", parameters: null);

    /// <summary>The proposal was already confirmed or rejected.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException ProposalNotPending() =>
        new("mrn_proposal_not_pending", "This proposal was already confirmed or rejected.");

    /// <summary>A record referenced by the request does not exist in the tenant.</summary>
    /// <param name="field">The request field.</param>
    /// <returns>The exception to throw.</returns>
    public static RequestValidationException UnknownReference(string field)
    {
        ArgumentNullException.ThrowIfNull(field);
        return RequestValidationException.ForField(field, $"The selected {field.Replace('_', ' ')} is invalid.");
    }

    /// <summary>The authorization code is already taken.</summary>
    /// <returns>The exception to throw.</returns>
    public static RequestValidationException AuthorizationCodeTaken() =>
        RequestValidationException.ForField("authorization_code", "The authorization code has already been taken.");

    /// <summary>The ceiling is lower than the guarantee in use.</summary>
    /// <param name="utilized">The guarantee in use.</param>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException CeilingBelowUtilized(decimal utilized) =>
        new("ceiling_below_utilized", "The ceiling cannot be lower than the guarantee already in use.", Parameters(("utilized", Money(utilized))));

    /// <summary>The authorization has lots or an engaged guarantee.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException AuthorizationInUse() =>
        new("authorization_in_use", "The authorization has lots or an engaged guarantee and cannot be deleted.");

    /// <summary>The MRN and item are already registered.</summary>
    /// <param name="mrn">The MRN.</param>
    /// <param name="item">The item.</param>
    /// <returns>The exception to throw.</returns>
    public static ConflictException MrnAlreadyRegistered(string mrn, int item) =>
        new("mrn_already_registered", "This MRN item is already registered.", Parameters(("mrn", mrn), ("item", item)));

    /// <summary>The authorization is not usable on the date of the operation.</summary>
    /// <param name="code">The authorization code.</param>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException AuthorizationInactive(string code) =>
        new("authorization_inactive", "The authorization is not active or not valid on the date of the operation.", Parameters(("code", code)));

    /// <summary>The authorization is an IVA warehouse.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException RegimeNotCustomsWarehouse() =>
        new("regime_not_customs_warehouse", "This authorization is an IVA warehouse: use the Art. 50-bis register.");

    /// <summary>The declaration type does not fit the regime.</summary>
    /// <param name="declaration">The declaration type.</param>
    /// <param name="regime">The regime.</param>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException DeclarationTypeNotAllowed(string declaration, string regime) =>
        new("declaration_type_not_allowed", "The declaration is not allowed for the regime.", Parameters(("declaration", declaration), ("regime", regime)));

    /// <summary>The MRN is malformed.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException InvalidMrn() =>
        new("invalid_mrn", "The MRN must have 18 characters: year, country and 14 alphanumerics.");

    /// <summary>The TARIC code is malformed.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException InvalidTaric() => new("invalid_taric", "The TARIC code must have 8 or 10 digits.");

    /// <summary>The guarantee ceiling would be exceeded.</summary>
    /// <param name="available">The guarantee available.</param>
    /// <param name="requested">The guarantee requested.</param>
    /// <param name="currency">The currency.</param>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException CguCeilingExceeded(decimal available, decimal requested, string currency) =>
        new(
            "cgu_ceiling_exceeded",
            "The CGU guarantee ceiling would be exceeded.",
            Parameters(("available", Money(available)), ("requested", Money(requested)), ("currency", currency)));

    /// <summary>The release exceeds the guarantee in use.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException CguReleaseExceedsUtilized() =>
        new("cgu_release_exceeds_utilized", "The release exceeds the guarantee in use.");

    /// <summary>The discharge date precedes the entry of a lot.</summary>
    /// <param name="mrn">The MRN.</param>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException DischargeBeforeEntry(string mrn) =>
        new("discharge_before_entry", "The discharge date precedes the entry of the MRN.", Parameters(("mrn", mrn)));

    /// <summary>A proposal has no quantity.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException ProposalQuantityRequired() =>
        new("mrn_proposal_quantity_required", "Enter the quantity entering the warehouse.");

    /// <summary>A proposal has no product.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException ProposalProductRequired() =>
        new("mrn_proposal_product_required", "Choose the product of the lot.");

    /// <summary>The authorization is not an IVA warehouse.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException RegimeNotVatDepot() =>
        new("regime_not_vat_depot", "This authorization is not an Art. 50-bis IVA warehouse.");

    /// <summary>The register holds less than asked.</summary>
    /// <param name="available">The quantity held.</param>
    /// <param name="requested">The quantity asked.</param>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException InsufficientDepotStock(decimal available, decimal requested) =>
        new(
            "insufficient_depot_stock",
            "The stock of the IVA warehouse is insufficient.",
            Parameters(("available", available), ("requested", requested)));

    /// <summary>The company has no contact of its own.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException SelfContactMissing() =>
        new("self_contact_missing", "Your own company contact (same VAT number) is missing, so the self-invoice cannot be issued.");

    private static string Money(decimal value) => value.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);

    private static Dictionary<string, object?> Parameters(params (string Key, object? Value)[] values) =>
        values.ToDictionary(v => v.Key, v => v.Value, StringComparer.Ordinal);
}
