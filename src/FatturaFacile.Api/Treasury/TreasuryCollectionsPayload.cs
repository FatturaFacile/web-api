// <copyright file="TreasuryCollectionsPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Treasury.Liquidity;
using FatturaFacile.Application.Treasury.Reconciliations;
using FatturaFacile.Application.Treasury.Riba;
using FluentValidation;

namespace FatturaFacile.Api.Treasury;

/// <summary>
/// Reads the JSON bodies of the Ri.Ba., reconciliation and liquidity forms, reporting values of the wrong type with the validation errors.
/// </summary>
public static class TreasuryCollectionsPayload
{
    /// <summary>Reads a Ri.Ba. batch to prepare.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CreateRibaBatchCommand> CreateRibaBatchAsync(JsonElement body, IValidator<CreateRibaBatchCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateRibaBatchCommand
        {
            BankAccountId = reader.ReadGuid(body, "bank_account_id"),
            SiaCode = reader.ReadString(body, "sia_code"),
            BatchReference = reader.ReadString(body, "batch_reference"),
            Receipts = reader.ReadArray(body, "receipts").Select((receipt, index) => ReadReceipt(reader, receipt, index)),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the collection of a Ri.Ba. receipt.</summary>
    /// <param name="id">The receipt.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<MarkRibaReceiptPaidCommand> MarkRibaReceiptPaidAsync(Guid id, JsonElement body, IValidator<MarkRibaReceiptPaidCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new MarkRibaReceiptPaidCommand(id) { PaidAt = reader.ReadDateOnly(body, "paid_at") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the insoluto of a Ri.Ba. receipt.</summary>
    /// <param name="id">The receipt.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<MarkRibaReceiptUnpaidCommand> MarkRibaReceiptUnpaidAsync(Guid id, JsonElement body, IValidator<MarkRibaReceiptUnpaidCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new MarkRibaReceiptUnpaidCommand(id)
        {
            Reason = reader.ReadString(body, "reason"),
            UnpaidAt = reader.ReadDateOnly(body, "unpaid_at"),
            Fee = reader.ReadDecimal(body, "fee"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a bank statement sent as JSON lines.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<ImportStatementLinesCommand> ImportStatementLinesAsync(JsonElement body, IValidator<ImportStatementLinesCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ImportStatementLinesCommand
        {
            BankAccountId = reader.ReadGuid(body, "bank_account_id"),
            StatementNumber = reader.ReadString(body, "statement_number"),
            StatementDate = reader.ReadDateOnly(body, "statement_date"),
            Format = reader.ReadString(body, "format"),
            OpeningBalance = reader.ReadDecimal(body, "opening_balance"),
            ClosingBalance = reader.ReadDecimal(body, "closing_balance"),
            Lines = reader.ReadArray(body, "lines").Select((line, index) => ReadLine(reader, line, index)),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the automatic reconciliation of a statement.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<AutoReconcileStatementCommand> AutoReconcileAsync(JsonElement body, IValidator<AutoReconcileStatementCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new AutoReconcileStatementCommand { BankStatementId = reader.ReadGuid(body, "bank_statement_id") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the manual match of a statement line.</summary>
    /// <param name="lineId">The statement line.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<MatchReconciliationLineCommand> MatchLineAsync(Guid lineId, JsonElement body, IValidator<MatchReconciliationLineCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new MatchReconciliationLineCommand(lineId)
        {
            BankReconciliationId = reader.ReadGuid(body, "bank_reconciliation_id"),
            MatchedEntityType = reader.ReadString(body, "matched_entity_type"),
            MatchedEntityId = reader.ReadGuid(body, "matched_entity_id"),
            AllocatedAmount = reader.ReadDecimal(body, "allocated_amount"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads an intercompany transfer.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<IntercompanyTransferCommand> IntercompanyTransferAsync(JsonElement body, IValidator<IntercompanyTransferCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new IntercompanyTransferCommand
        {
            SourceBankAccountId = reader.ReadGuid(body, "source_bank_account_id"),
            DestinationBankAccountId = reader.ReadGuid(body, "destination_bank_account_id"),
            Amount = reader.ReadDecimal(body, "amount"),
            TransferDate = reader.ReadDateOnly(body, "transfer_date"),
            IntercompanyInterestRate = reader.ReadDecimal(body, "intercompany_interest_rate"),
            CashPoolId = reader.ReadGuid(body, "cash_pool_id"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static RibaReceiptInput ReadReceipt(JsonFieldReader reader, JsonElement receipt, int index)
    {
        var key = "receipts." + index.ToString(CultureInfo.InvariantCulture) + ".";
        return new RibaReceiptInput(
            reader.ReadGuid(receipt, "invoice_id", key + "invoice_id").Value,
            reader.ReadDateOnly(receipt, "due_date", key + "due_date").Value,
            reader.ReadDecimal(receipt, "amount", key + "amount").Value,
            reader.ReadString(receipt, "debtor_abi", key + "debtor_abi").Value,
            reader.ReadString(receipt, "debtor_cab", key + "debtor_cab").Value);
    }

    private static StatementLineInput ReadLine(JsonFieldReader reader, JsonElement line, int index)
    {
        var key = "lines." + index.ToString(CultureInfo.InvariantCulture) + ".";
        return new StatementLineInput(
            reader.ReadDateOnly(line, "booking_date", key + "booking_date").Value,
            reader.ReadDateOnly(line, "value_date", key + "value_date").Value,
            reader.ReadDecimal(line, "amount", key + "amount").Value,
            reader.ReadString(line, "bank_reference", key + "bank_reference").Value,
            reader.ReadString(line, "customer_reference", key + "customer_reference").Value,
            reader.ReadString(line, "counterparty_name", key + "counterparty_name").Value,
            reader.ReadString(line, "counterparty_iban", key + "counterparty_iban").Value,
            reader.ReadString(line, "remittance_information", key + "remittance_information").Value);
    }
}
