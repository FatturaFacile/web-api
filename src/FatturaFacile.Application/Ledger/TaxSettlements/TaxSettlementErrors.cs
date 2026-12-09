// <copyright file="TaxSettlementErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Ledger.TaxSettlements;

/// <summary>
/// The refusals of the VAT settlements, the VAT registers and the VAT code packs, with the codes the translations use.
/// </summary>
public static class TaxSettlementErrors
{
    /// <summary>
    /// The code of a settlement that does not exist.
    /// </summary>
    public const string SettlementNotFound = "ledger_tax_settlement_not_found";

    /// <summary>
    /// The code of a settlement that is not in the calculated status.
    /// </summary>
    public const string NotCalculated = "ledger_tax_settlement_not_calculated";

    /// <summary>
    /// The code of a settlement that is not in the posted status.
    /// </summary>
    public const string NotPosted = "ledger_tax_settlement_not_posted";

    /// <summary>
    /// The code of the error raised when the ledger changed after a settlement was calculated.
    /// </summary>
    public const string LedgerChanged = "ledger_tax_settlement_ledger_changed";

    /// <summary>
    /// The code of a VAT register type that does not exist.
    /// </summary>
    public const string RegisterTypeNotFound = "ledger_vat_register_type_not_found";

    /// <summary>
    /// The code of a VAT code pack that does not exist.
    /// </summary>
    public const string CodePackNotFound = "ledger_vat_code_pack_not_found";

    /// <summary>
    /// Creates the refusal of a settlement that does not exist.
    /// </summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException Missing() =>
        new(SettlementNotFound, "The VAT settlement does not exist.", parameters: null);

    /// <summary>
    /// Creates the refusal of a register type that does not exist.
    /// </summary>
    /// <param name="type">The type that was asked for.</param>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException UnknownRegister(string type) =>
        new(RegisterTypeNotFound, $"The VAT register [{type}] does not exist.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["type"] = type });

    /// <summary>
    /// Creates the refusal of a VAT code pack that does not exist.
    /// </summary>
    /// <param name="country">The country that was asked for.</param>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException UnknownCodePack(string country) =>
        new(CodePackNotFound, $"There is no VAT code pack for [{country}].", new Dictionary<string, object?>(StringComparer.Ordinal) { ["country"] = country });

    /// <summary>
    /// Creates the refusal of a settlement that is not calculated any more.
    /// </summary>
    /// <param name="status">The status of the settlement.</param>
    /// <returns>The exception (409).</returns>
    public static ConflictException NotCalculatedYet(string status) =>
        new(NotCalculated, $"Only a calculated VAT settlement can be posted; this one is [{status}].", Status(status));

    /// <summary>
    /// Creates the refusal of a settlement that is not posted.
    /// </summary>
    /// <param name="status">The status of the settlement.</param>
    /// <returns>The exception (409).</returns>
    public static ConflictException NotPostedYet(string status) =>
        new(NotPosted, $"Only a posted VAT settlement can be paid; this one is [{status}].", Status(status));

    /// <summary>
    /// Creates the refusal of a settlement whose figures no longer describe the ledger.
    /// </summary>
    /// <returns>The exception (409).</returns>
    public static ConflictException LedgerChangedSince() =>
        new(LedgerChanged, "The ledger changed after this VAT settlement was calculated: calculate it again before posting.", new Dictionary<string, object?>(StringComparer.Ordinal));

    /// <summary>
    /// Creates a validation refusal on a field.
    /// </summary>
    /// <param name="field">The field of the request.</param>
    /// <param name="message">The reason.</param>
    /// <returns>The exception (422).</returns>
    public static RequestValidationException Refuse(string field, string message) => RequestValidationException.ForField(field, message);

    private static Dictionary<string, object?> Status(string value) =>
        new(StringComparer.Ordinal) { ["status"] = value };
}
