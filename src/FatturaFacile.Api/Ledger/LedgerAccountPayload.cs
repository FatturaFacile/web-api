// <copyright file="LedgerAccountPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Ledger.Accounts;
using FluentValidation;

namespace FatturaFacile.Api.Ledger;

/// <summary>
/// The fields of an account request body, read with partial-update semantics (absent, null or value): the body of the creation and
/// of the update of an account (Laravel "StoreChartOfAccountRequest").
/// </summary>
public sealed class LedgerAccountPayload
{
    private readonly JsonFieldReader _reader;
    private readonly SaveLedgerAccountCommand _template;

    private LedgerAccountPayload(JsonFieldReader reader, SaveLedgerAccountCommand template)
    {
        _reader = reader;
        _template = template;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static LedgerAccountPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var template = new SaveLedgerAccountCommand
        {
            AccountCode = reader.ReadString(body, "account_code"),
            Name = reader.ReadString(body, "name"),
            AccountName = reader.ReadString(body, "account_name"),
            Description = reader.ReadString(body, "description"),
            AccountClass = reader.ReadString(body, "account_class"),
            AccountType = reader.ReadString(body, "account_type"),
            NormalBalance = reader.ReadString(body, "normal_balance"),
            ParentAccountId = reader.ReadGuid(body, "parent_account_id"),
            Currency = reader.ReadString(body, "currency"),
            VatCodeId = reader.ReadGuid(body, "vat_code_id"),
            DefaultCostCenterId = reader.ReadGuid(body, "default_cost_center_id"),
            OpenItemsEnabled = reader.ReadBoolean(body, "open_items_enabled"),
            AllowedCurrencies = reader.ReadStringList(body, "allowed_currencies"),
            IsPostable = reader.ReadBoolean(body, "is_postable"),
            IsReconciliationAccount = reader.ReadBoolean(body, "is_reconciliation_account"),
            ReconciliationType = reader.ReadString(body, "reconciliation_type"),
            AllowsManualPosting = reader.ReadBoolean(body, "allows_manual_posting"),
            IsCostCenterMandatory = reader.ReadBoolean(body, "is_cost_center_mandatory"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            TemplateCode = reader.ReadString(body, "template_code"),
            StatutoryCode = reader.ReadString(body, "statutory_code"),
            ReportingClass = reader.ReadString(body, "reporting_class"),
        };
        return new LedgerAccountPayload(reader, template);
    }

    /// <summary>
    /// Builds the save command and fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="id">The account to update, or <see langword="null"/> to create one.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<SaveLedgerAccountCommand> EnsureTypesAsync(Guid? id, IValidator<SaveLedgerAccountCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_template with { Id = id }, validator, cancellationToken);
}
