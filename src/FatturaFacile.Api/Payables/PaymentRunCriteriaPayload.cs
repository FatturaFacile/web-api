// <copyright file="PaymentRunCriteriaPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Payables;
using FluentValidation;

namespace FatturaFacile.Api.Payables;

/// <summary>
/// The body of the payment run preview and creation endpoints: currency, cutoff_date, execution_date, bank_account_id,
/// include_skonto, net_credit_notes, supplier_ids, item_ids, set_off_ids and notes.
/// </summary>
public sealed class PaymentRunCriteriaPayload
{
    private readonly JsonFieldReader _reader;
    private readonly PaymentRunCriteriaInput _criteria;

    private PaymentRunCriteriaPayload(JsonFieldReader reader, PaymentRunCriteriaInput criteria)
    {
        _reader = reader;
        _criteria = criteria;
    }

    /// <summary>
    /// Reads the body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static PaymentRunCriteriaPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var criteria = new PaymentRunCriteriaInput
        {
            Currency = reader.ReadString(body, "currency"),
            CutoffDate = reader.ReadString(body, "cutoff_date"),
            ExecutionDate = reader.ReadString(body, "execution_date"),
            BankAccountId = reader.ReadGuid(body, "bank_account_id"),
            IncludeSkonto = reader.ReadBoolean(body, "include_skonto"),
            NetCreditNotes = reader.ReadBoolean(body, "net_credit_notes"),
            SupplierIds = reader.ReadStringList(body, "supplier_ids"),
            ItemIds = reader.ReadStringList(body, "item_ids"),
            SetOffIds = reader.ReadStringList(body, "set_off_ids"),
            Notes = reader.ReadString(body, "notes"),
        };
        return new PaymentRunCriteriaPayload(reader, criteria);
    }

    /// <summary>
    /// Builds the preview query once the types and the rules are checked.
    /// </summary>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public Task<PreviewPaymentRunQuery> EnsurePreviewAsync(IValidator<PreviewPaymentRunQuery> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new PreviewPaymentRunQuery(_criteria), validator, cancellationToken);

    /// <summary>
    /// Builds the creation command once the types and the rules are checked.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<CreatePaymentRunCommand> EnsureCreateAsync(IValidator<CreatePaymentRunCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new CreatePaymentRunCommand(_criteria), validator, cancellationToken);
}
