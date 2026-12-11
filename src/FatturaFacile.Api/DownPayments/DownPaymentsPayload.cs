// <copyright file="DownPaymentsPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.DownPayments.Chains;
using FatturaFacile.Application.DownPayments.Common;
using FatturaFacile.Application.DownPayments.Deposits;
using FatturaFacile.Application.DownPayments.Settlement;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Api.DownPayments;

/// <summary>
/// Reads the JSON bodies of the down payment forms, reporting values of the wrong type with the validation errors.
/// </summary>
public static class DownPaymentsPayload
{
    /// <summary>Reads the plan of a chain to preview.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public static Task<PreviewChainPlanQuery> PreviewPlanAsync(JsonElement body, IValidator<PreviewChainPlanQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = new PreviewChainPlanQuery(Plan(reader, body));
        return reader.EnsureTypesAsync(query, validator, cancellationToken);
    }

    /// <summary>Reads a new chain.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateChainCommand> CreateChainAsync(JsonElement body, IValidator<CreateChainCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateChainCommand(Plan(reader, body)) { Notes = reader.ReadString(body, "notes") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the emission of an installment.</summary>
    /// <param name="chainId">The chain.</param>
    /// <param name="installmentId">The installment.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<EmitInstallmentCommand> EmitAsync(Guid chainId, Guid installmentId, JsonElement body, IValidator<EmitInstallmentCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new EmitInstallmentCommand(chainId, installmentId)
        {
            Date = reader.ReadDateOnly(body, "date"),
            DueDate = reader.ReadDateOnly(body, "due_date"),
            PaymentDate = reader.ReadDateOnly(body, "payment_date"),
            PaymentAccount = reader.ReadString(body, "payment_account"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the confirmation of the payment of a deposit.</summary>
    /// <param name="chainId">The chain.</param>
    /// <param name="depositId">The deposit.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ConfirmDepositPaymentCommand> ConfirmDepositAsync(Guid chainId, Guid depositId, JsonElement body, IValidator<ConfirmDepositPaymentCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ConfirmDepositPaymentCommand(chainId, depositId)
        {
            PaidAt = reader.ReadDateOnly(body, "paid_at"),
            Reference = reader.ReadString(body, "reference"),
            PaymentMethod = reader.ReadString(body, "payment_method"),
            PaymentAccount = reader.ReadString(body, "payment_account"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the resolution of a deposit to preview.</summary>
    /// <param name="chainId">The chain.</param>
    /// <param name="depositId">The deposit.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public static Task<PreviewDepositResolutionQuery> PreviewResolutionAsync(Guid chainId, Guid depositId, JsonElement body, IValidator<PreviewDepositResolutionQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = new PreviewDepositResolutionQuery(chainId, depositId)
        {
            Resolution = reader.ReadString(body, "resolution"),
            Date = reader.ReadDateOnly(body, "date"),
            RefundMode = reader.ReadString(body, "refund_mode"),
            PaymentAccount = reader.ReadString(body, "payment_account"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(query, validator, cancellationToken);
    }

    /// <summary>Reads the resolution of a deposit.</summary>
    /// <param name="chainId">The chain.</param>
    /// <param name="depositId">The deposit.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ResolveDepositCommand> ResolveDepositAsync(Guid chainId, Guid depositId, JsonElement body, IValidator<ResolveDepositCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ResolveDepositCommand(chainId, depositId)
        {
            Resolution = reader.ReadString(body, "resolution"),
            Date = reader.ReadDateOnly(body, "date"),
            RefundMode = reader.ReadString(body, "refund_mode"),
            PaymentAccount = reader.ReadString(body, "payment_account"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the final settlement of a chain.</summary>
    /// <param name="chainId">The chain.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<GenerateFinalSettlementCommand> FinalSettlementAsync(Guid chainId, JsonElement body, IValidator<GenerateFinalSettlementCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new GenerateFinalSettlementCommand(chainId)
        {
            Date = reader.ReadDateOnly(body, "date"),
            DueDate = reader.ReadDateOnly(body, "due_date"),
            DocumentType = reader.ReadString(body, "document_type"),
            PaymentMethod = reader.ReadString(body, "payment_method"),
            ImputeDepositIds = reader.ReadStringList(body, "impute_deposit_ids"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the credit note to preview.</summary>
    /// <param name="chainId">The chain.</param>
    /// <param name="linkId">The link of the advance invoice.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public static Task<PreviewAdvanceCreditNoteQuery> PreviewCreditNoteAsync(Guid chainId, Guid linkId, JsonElement body, IValidator<PreviewAdvanceCreditNoteQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = new PreviewAdvanceCreditNoteQuery(chainId, linkId, Credit(reader, body));
        return reader.EnsureTypesAsync(query, validator, cancellationToken);
    }

    /// <summary>Reads the credit note to issue.</summary>
    /// <param name="chainId">The chain.</param>
    /// <param name="linkId">The link of the advance invoice.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<IssueAdvanceCreditNoteCommand> IssueCreditNoteAsync(Guid chainId, Guid linkId, JsonElement body, IValidator<IssueAdvanceCreditNoteCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new IssueAdvanceCreditNoteCommand(chainId, linkId, Credit(reader, body));
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the confirmation of the payment of a pro-forma request.</summary>
    /// <param name="chainId">The chain.</param>
    /// <param name="linkId">The link of the request.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ConfirmProformaPaymentCommand> ConfirmProformaAsync(Guid chainId, Guid linkId, JsonElement body, IValidator<ConfirmProformaPaymentCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ConfirmProformaPaymentCommand(chainId, linkId)
        {
            PaidAt = reader.ReadDateOnly(body, "paid_at"),
            Reference = reader.ReadString(body, "reference"),
            PaymentMethod = reader.ReadString(body, "payment_method"),
            PaymentAccount = reader.ReadString(body, "payment_account"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static string Path(string array, int index, string field) => $"{array}.{index.ToString(CultureInfo.InvariantCulture)}.{field}";

    private static ChainPlanSpec Plan(JsonFieldReader reader, JsonElement body) =>
        new()
        {
            SourceType = reader.ReadString(body, "source_type"),
            SourceId = reader.ReadGuid(body, "source_id"),
            Template = reader.ReadString(body, "template"),
            Installments = Installments(reader, body),
            Contract = Contract(reader, body),
        };

    private static Optional<IReadOnlyList<InstallmentSpec>?> Installments(JsonFieldReader reader, JsonElement body)
    {
        var raw = reader.ReadArray(body, "installments");
        if (!raw.HasValue)
        {
            return default;
        }

        IReadOnlyList<InstallmentSpec>? items = raw.Value?
            .Select((item, index) => new InstallmentSpec(
                reader.ReadString(item, "milestone_label", Path("installments", index, "milestone_label")),
                reader.ReadString(item, "trigger_type", Path("installments", index, "trigger_type")),
                reader.ReadDateOnly(item, "due_date", Path("installments", index, "due_date")),
                reader.ReadString(item, "calculation_mode", Path("installments", index, "calculation_mode")),
                reader.ReadDecimal(item, "percentage", Path("installments", index, "percentage")),
                reader.ReadDecimal(item, "amount", Path("installments", index, "amount")),
                reader.ReadString(item, "instrument_type", Path("installments", index, "instrument_type"))))
            .ToList();
        return new Optional<IReadOnlyList<InstallmentSpec>?>(items);
    }

    private static Optional<ContractSpec?> Contract(JsonFieldReader reader, JsonElement body)
    {
        var raw = reader.ReadStructure(body, "contract");
        if (!raw.HasValue)
        {
            return default;
        }

        if (raw.Value is not { ValueKind: JsonValueKind.Object } contract)
        {
            return new Optional<ContractSpec?>(value: null);
        }

        var lines = reader.ReadArray(contract, "lines", "contract.lines");
        Optional<IReadOnlyList<ContractLineSpec>?> specs = default;
        if (lines.HasValue)
        {
            IReadOnlyList<ContractLineSpec>? items = lines.Value?
                .Select((item, index) => new ContractLineSpec(
                    reader.ReadString(item, "description", Path("contract.lines", index, "description")),
                    reader.ReadDecimal(item, "vat_rate", Path("contract.lines", index, "vat_rate")),
                    reader.ReadDecimal(item, "net", Path("contract.lines", index, "net"))))
                .ToList();
            specs = new Optional<IReadOnlyList<ContractLineSpec>?>(items);
        }

        return new Optional<ContractSpec?>(new ContractSpec(
            reader.ReadGuid(contract, "customer_id", "contract.customer_id"),
            reader.ReadString(contract, "number", "contract.number"),
            reader.ReadString(contract, "currency", "contract.currency"),
            specs));
    }

    private static CreditNoteSpec Credit(JsonFieldReader reader, JsonElement body)
    {
        var raw = reader.ReadArray(body, "lines");
        Optional<IReadOnlyList<CreditLineSpec>?> lines = default;
        if (raw.HasValue)
        {
            IReadOnlyList<CreditLineSpec>? items = raw.Value?
                .Select((item, index) => new CreditLineSpec(
                    reader.ReadDecimal(item, "vat_rate", Path("lines", index, "vat_rate")),
                    reader.ReadDecimal(item, "net", Path("lines", index, "net"))))
                .ToList();
            lines = new Optional<IReadOnlyList<CreditLineSpec>?>(items);
        }

        return new CreditNoteSpec
        {
            Mode = reader.ReadString(body, "mode"),
            Amount = reader.ReadDecimal(body, "amount"),
            Lines = lines,
            Date = reader.ReadDateOnly(body, "date"),
            Reason = reader.ReadString(body, "reason"),
        };
    }
}
