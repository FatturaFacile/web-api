// <copyright file="TreasuryPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Treasury.BankAccounts;
using FatturaFacile.Application.Treasury.CashForecasts;
using FatturaFacile.Application.Treasury.CashRegisters;
using FatturaFacile.Application.Treasury.Forecasts;
using FatturaFacile.Application.Treasury.Iban;
using FatturaFacile.Application.Treasury.Movements;
using FatturaFacile.Application.Treasury.PagoPa;
using FatturaFacile.Application.Treasury.PaymentBatches;
using FatturaFacile.Application.Treasury.PaymentProposals;
using FatturaFacile.Application.Treasury.Statements;
using FluentValidation;

namespace FatturaFacile.Api.Treasury;

/// <summary>
/// Reads the JSON bodies of the treasury forms, reporting values of the wrong type with the validation errors.
/// </summary>
public static class TreasuryPayload
{
    /// <summary>Reads a new bank account.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CreateBankAccountCommand> CreateBankAccountAsync(JsonElement body, IValidator<CreateBankAccountCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateBankAccountCommand
        {
            BankName = reader.ReadString(body, "bank_name"),
            BranchName = reader.ReadString(body, "branch_name"),
            Iban = reader.ReadString(body, "iban"),
            BicSwift = reader.ReadString(body, "bic_swift"),
            QrIban = reader.ReadString(body, "qr_iban"),
            QrIid = reader.ReadString(body, "qr_iid"),
            BesrId = reader.ReadString(body, "besr_id"),
            PreferredPainVersion = reader.ReadString(body, "preferred_pain_version"),
            ReconciliationTolerance = reader.ReadDecimal(body, "reconciliation_tolerance"),
            ReconciliationMaxFee = reader.ReadDecimal(body, "reconciliation_max_fee"),
            AccountNumber = reader.ReadString(body, "account_number"),
            Currency = reader.ReadString(body, "currency"),
            AccountType = reader.ReadString(body, "account_type"),
            GlAccountId = reader.ReadGuid(body, "gl_account_id"),
            OverdraftLimit = reader.ReadDecimal(body, "overdraft_limit"),
            CreditLineLimit = reader.ReadDecimal(body, "credit_line_limit"),
            OpeningBalance = reader.ReadDecimal(body, "opening_balance"),
            IsDefault = reader.ReadBoolean(body, "is_default"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of a bank account.</summary>
    /// <param name="id">The bank account.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<UpdateBankAccountCommand> UpdateBankAccountAsync(Guid id, JsonElement body, IValidator<UpdateBankAccountCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateBankAccountCommand(id)
        {
            BankName = reader.ReadString(body, "bank_name"),
            BranchName = reader.ReadString(body, "branch_name"),
            Iban = reader.ReadString(body, "iban"),
            BicSwift = reader.ReadString(body, "bic_swift"),
            QrIban = reader.ReadString(body, "qr_iban"),
            QrIid = reader.ReadString(body, "qr_iid"),
            BesrId = reader.ReadString(body, "besr_id"),
            PreferredPainVersion = reader.ReadString(body, "preferred_pain_version"),
            ReconciliationTolerance = reader.ReadDecimal(body, "reconciliation_tolerance"),
            ReconciliationMaxFee = reader.ReadDecimal(body, "reconciliation_max_fee"),
            AccountNumber = reader.ReadString(body, "account_number"),
            Currency = reader.ReadString(body, "currency"),
            AccountType = reader.ReadString(body, "account_type"),
            GlAccountId = reader.ReadGuid(body, "gl_account_id"),
            OverdraftLimit = reader.ReadDecimal(body, "overdraft_limit"),
            CreditLineLimit = reader.ReadDecimal(body, "credit_line_limit"),
            OpeningBalance = reader.ReadDecimal(body, "opening_balance"),
            IsDefault = reader.ReadBoolean(body, "is_default"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a transfer between two bank accounts.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<TransferBankFundsCommand> TransferAsync(JsonElement body, IValidator<TransferBankFundsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new TransferBankFundsCommand
        {
            FromBankAccountId = reader.ReadGuid(body, "from_bank_account_id"),
            ToBankAccountId = reader.ReadGuid(body, "to_bank_account_id"),
            Amount = reader.ReadDecimal(body, "amount"),
            TransferDate = reader.ReadDateOnly(body, "transfer_date"),
            Description = reader.ReadString(body, "description"),
            IdempotencyKey = reader.ReadString(body, "idempotency_key"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a bank fee or interest.</summary>
    /// <param name="id">The bank account.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<PostBankChargeCommand> ChargeAsync(Guid id, JsonElement body, IValidator<PostBankChargeCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new PostBankChargeCommand(id)
        {
            MovementType = reader.ReadString(body, "movement_type"),
            Amount = reader.ReadDecimal(body, "amount"),
            MovementDate = reader.ReadDateOnly(body, "movement_date"),
            Description = reader.ReadString(body, "description"),
            IdempotencyKey = reader.ReadString(body, "idempotency_key"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a new cash register.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CreateCashRegisterCommand> CreateCashRegisterAsync(JsonElement body, IValidator<CreateCashRegisterCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateCashRegisterCommand
        {
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            Currency = reader.ReadString(body, "currency"),
            GlAccountId = reader.ReadGuid(body, "gl_account_id"),
            OpeningBalance = reader.ReadDecimal(body, "opening_balance"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a receipt or a payment of a cash register.</summary>
    /// <param name="id">The cash register.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<PostCashMovementCommand> CashMovementAsync(Guid id, JsonElement body, IValidator<PostCashMovementCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new PostCashMovementCommand(id)
        {
            MovementDate = reader.ReadDateOnly(body, "movement_date"),
            Direction = reader.ReadString(body, "direction"),
            PaymentMethod = reader.ReadString(body, "payment_method"),
            Amount = reader.ReadDecimal(body, "amount"),
            CounterAccountId = reader.ReadGuid(body, "counter_account_id"),
            Description = reader.ReadString(body, "description"),
            Reference = reader.ReadString(body, "reference"),
            IdempotencyKey = reader.ReadString(body, "idempotency_key"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the closing of a day of a cash register.</summary>
    /// <param name="id">The cash register.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CloseCashRegisterCommand> CloseCashRegisterAsync(Guid id, JsonElement body, IValidator<CloseCashRegisterCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CloseCashRegisterCommand(id)
        {
            ClosingDate = reader.ReadDateOnly(body, "closing_date"),
            CountedBalance = reader.ReadDecimal(body, "counted_balance"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a payment proposal to prepare.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CreatePaymentProposalCommand> CreatePaymentProposalAsync(JsonElement body, IValidator<CreatePaymentProposalCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreatePaymentProposalCommand
        {
            BankAccountId = reader.ReadGuid(body, "bank_account_id"),
            ExecutionDate = reader.ReadDateOnly(body, "execution_date"),
            DueUntil = reader.ReadDateOnly(body, "due_until"),
            IncludeDiscounts = reader.ReadBoolean(body, "include_discounts"),
            Format = reader.ReadString(body, "format"),
            SupplierIds = reader.ReadStringList(body, "supplier_ids"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the rejection of a payment proposal.</summary>
    /// <param name="id">The proposal.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<RejectPaymentProposalCommand> RejectPaymentProposalAsync(Guid id, JsonElement body, IValidator<RejectPaymentProposalCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RejectPaymentProposalCommand(id) { Reason = reader.ReadString(body, "reason") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads an IBAN to check.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated query.</returns>
    public static Task<CheckIbanQuery> CheckIbanAsync(JsonElement body, IValidator<CheckIbanQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = new CheckIbanQuery { Iban = reader.ReadString(body, "iban") };
        return reader.EnsureTypesAsync(query, validator, cancellationToken);
    }

    /// <summary>Reads a pagoPA notice to issue.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CreatePagoPaNoticeCommand> CreatePagoPaNoticeAsync(JsonElement body, IValidator<CreatePagoPaNoticeCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreatePagoPaNoticeCommand
        {
            InvoiceId = reader.ReadGuid(body, "invoice_id"),
            ReferenceType = reader.ReadString(body, "reference_type"),
            ReferenceId = reader.ReadGuid(body, "reference_id"),
            DebtorName = reader.ReadString(body, "debtor_name"),
            DebtorFiscalCode = reader.ReadString(body, "debtor_fiscal_code"),
            Amount = reader.ReadDecimal(body, "amount"),
            Currency = reader.ReadString(body, "currency"),
            DueDate = reader.ReadDateOnly(body, "due_date"),
            Causale = reader.ReadString(body, "causale"),
            CreditorFiscalCode = reader.ReadString(body, "creditor_fiscal_code"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a forecast scenario to create.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CreateForecastScenarioCommand> CreateForecastScenarioAsync(JsonElement body, IValidator<CreateForecastScenarioCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateForecastScenarioCommand
        {
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            Description = reader.ReadString(body, "description"),
            CollectionDelayDays = reader.ReadInt(body, "collection_delay_days"),
            DisbursementAccelerationDays = reader.ReadInt(body, "disbursement_acceleration_days"),
            SalesGrowthFactor = reader.ReadDecimal(body, "sales_growth_factor"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a recurring cash item to create.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CreateRecurringCashItemCommand> CreateRecurringCashItemAsync(JsonElement body, IValidator<CreateRecurringCashItemCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateRecurringCashItemCommand
        {
            Name = reader.ReadString(body, "name"),
            Category = reader.ReadString(body, "category"),
            Direction = reader.ReadString(body, "direction"),
            Amount = reader.ReadDecimal(body, "amount"),
            Currency = reader.ReadString(body, "currency"),
            Frequency = reader.ReadString(body, "frequency"),
            NextDate = reader.ReadDateOnly(body, "next_date"),
            EndDate = reader.ReadDateOnly(body, "end_date"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a payment batch to prepare.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CreatePaymentBatchCommand> CreatePaymentBatchAsync(JsonElement body, IValidator<CreatePaymentBatchCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreatePaymentBatchCommand
        {
            BankAccountId = reader.ReadGuid(body, "bank_account_id"),
            BatchReference = reader.ReadString(body, "batch_reference"),
            PaymentMethod = reader.ReadString(body, "payment_method"),
            ExecutionDate = reader.ReadDateOnly(body, "execution_date"),
            Currency = reader.ReadString(body, "currency"),
            Lines = reader.ReadArray(body, "lines").Select((line, index) => ReadPaymentLine(reader, line, index)),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the export of a payment batch.</summary>
    /// <param name="id">The batch.</param>
    /// <param name="body">The body, if any.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<ExportPaymentBatchCommand> ExportPaymentBatchAsync(Guid id, JsonElement? body, IValidator<ExportPaymentBatchCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ExportPaymentBatchCommand(id) { Protocol = reader.ReadString(body ?? default, "protocol") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the manual confirmation of a payment batch.</summary>
    /// <param name="id">The batch.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<ConfirmPaymentBatchCommand> ConfirmPaymentBatchAsync(Guid id, JsonElement body, IValidator<ConfirmPaymentBatchCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ConfirmPaymentBatchCommand(id)
        {
            BankReference = reader.ReadString(body, "bank_reference"),
            ValueDate = reader.ReadDateOnly(body, "value_date"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the pain.002 status report of a payment batch.</summary>
    /// <param name="id">The batch.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<ImportPain002Command> ImportPain002Async(Guid id, JsonElement body, IValidator<ImportPain002Command> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ImportPain002Command(id) { Xml = reader.ReadString(body, "xml") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the cancellation of a payment batch.</summary>
    /// <param name="id">The batch.</param>
    /// <param name="body">The body, if any.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CancelPaymentBatchCommand> CancelPaymentBatchAsync(Guid id, JsonElement? body, IValidator<CancelPaymentBatchCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CancelPaymentBatchCommand(id) { Reason = reader.ReadString(body ?? default, "reason") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a CSV statement profile to save.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CreateCsvProfileCommand> CreateCsvProfileAsync(JsonElement body, IValidator<CreateCsvProfileCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var columns = reader.ReadObject(body, "columns");
        var command = new CreateCsvProfileCommand
        {
            Name = reader.ReadString(body, "name"),
            AccountIban = reader.ReadString(body, "account_iban"),
            Currency = reader.ReadString(body, "currency"),
            Delimiter = reader.ReadString(body, "delimiter"),
            HasHeader = reader.ReadBoolean(body, "has_header"),
            DateFormat = reader.ReadString(body, "date_format"),
            DecimalSeparator = reader.ReadString(body, "decimal_separator"),
            ThousandsSeparator = reader.ReadString(body, "thousands_separator"),
            Columns = columns.HasValue && columns.Value is { } map
                ? new Optional<IReadOnlyDictionary<string, string?>?>(map.ToDictionary(c => c.Key, c => ColumnText(c.Value), StringComparer.Ordinal))
                : default,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a cash forecast to generate.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<GenerateCashForecastCommand> GenerateCashForecastAsync(JsonElement body, IValidator<GenerateCashForecastCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new GenerateCashForecastCommand
        {
            ScenarioCode = reader.ReadString(body, "scenario_code"),
            HorizonDays = reader.ReadInt(body, "horizon_days"),
            CalculationDate = reader.ReadDateOnly(body, "calculation_date"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static PaymentLineInput ReadPaymentLine(JsonFieldReader reader, JsonElement line, int index)
    {
        var key = "lines." + index.ToString(CultureInfo.InvariantCulture) + ".";
        return new PaymentLineInput(
            reader.ReadString(line, "recipient_name", key + "recipient_name").Value,
            reader.ReadString(line, "recipient_iban", key + "recipient_iban").Value,
            reader.ReadString(line, "recipient_bic", key + "recipient_bic").Value,
            reader.ReadDecimal(line, "amount", key + "amount").Value,
            reader.ReadString(line, "currency", key + "currency").Value,
            reader.ReadString(line, "remittance_reference", key + "remittance_reference").Value,
            reader.ReadGuid(line, "invoice_id", key + "invoice_id").Value);
    }

    private static string? ColumnText(JsonElement value) => value.ValueKind switch
    {
        JsonValueKind.Null => null,
        JsonValueKind.Undefined => null,
        JsonValueKind.String => value.GetString(),
        JsonValueKind.Number => value.GetRawText(),
        JsonValueKind.True => value.GetRawText(),
        JsonValueKind.False => value.GetRawText(),
        JsonValueKind.Object => value.GetRawText(),
        JsonValueKind.Array => value.GetRawText(),
        _ => null,
    };
}
