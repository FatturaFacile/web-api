// <copyright file="TaxPaymentFlowPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.TaxPayments;
using FatturaFacile.Application.Treasury.Common;
using FluentValidation;

namespace FatturaFacile.Api.TaxPayments;

/// <summary>Reads the bodies of the compilation, ravvedimento and Swiss requests.</summary>
public static class TaxPaymentFlowPayload
{
    /// <summary>Reads the body of <see cref="CompileTaxF24Command"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CompileTaxF24Command> CompileAsync(JsonElement body, IValidator<CompileTaxF24Command> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CompileTaxF24Command
        {
            Year = reader.ReadInt(body, "year").Value,
            PeriodType = reader.ReadString(body, "period_type").Value,
            Period = reader.ReadInt(body, "period").Value,
            Sources = reader.ReadStringList(body, "sources").Value,
            ApplyCredits = reader.ReadBoolean(body, "apply_credits").Value ?? false,
            PaymentDueDate = reader.ReadDateOnly(body, "payment_due_date").Value,
            ModelType = reader.ReadString(body, "model_type").Value,
            BankAccountId = reader.ReadGuid(body, "bank_account_id").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a ravvedimento simulation.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public static Task<SimulateTaxRavvedimentoQuery> SimulateAsync(JsonElement body, IValidator<SimulateTaxRavvedimentoQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        return reader.EnsureTypesAsync(new SimulateTaxRavvedimentoQuery(Ravvedimento(reader, body)), validator, cancellationToken);
    }

    /// <summary>Reads the body of a stored ravvedimento.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<StoreTaxRavvedimentoCommand> StoreRavvedimentoAsync(JsonElement body, IValidator<StoreTaxRavvedimentoCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        return reader.EnsureTypesAsync(new StoreTaxRavvedimentoCommand(Ravvedimento(reader, body)), validator, cancellationToken);
    }

    /// <summary>Reads the body of a ravvedimento added to a delegation.</summary>
    /// <param name="id">The delegation.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ApplyTaxRavvedimentoCommand> ApplyRavvedimentoAsync(Guid id, JsonElement body, IValidator<ApplyTaxRavvedimentoCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        return reader.EnsureTypesAsync(new ApplyTaxRavvedimentoCommand(id, Ravvedimento(reader, body)), validator, cancellationToken);
    }

    /// <summary>Reads the form of a quietanza.</summary>
    /// <param name="id">The delegation.</param>
    /// <param name="form">The form fields as an object.</param>
    /// <param name="receipt">The receipt.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ReconcileTaxF24Command> ReconcileAsync(Guid id, JsonElement form, TreasuryUpload? receipt, IValidator<ReconcileTaxF24Command> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ReconcileTaxF24Command
        {
            Id = id,
            ProtocolNumber = reader.ReadString(form, "protocol_number").Value,
            PaidOn = reader.ReadDateOnly(form, "paid_on").Value,
            Receipt = receipt,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="SyncTaxSwissScheduleCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SyncTaxSwissScheduleCommand> SyncAsync(JsonElement body, IValidator<SyncTaxSwissScheduleCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SyncTaxSwissScheduleCommand
        {
            TaxYear = reader.ReadInt(body, "tax_year").Value,
            AuthorityLevel = reader.ReadString(body, "authority_level").Value,
            CantonCode = reader.ReadString(body, "canton_code").Value,
            VatMethod = reader.ReadString(body, "vat_method").Value,
            YtdProfit = reader.ReadDecimal(body, "ytd_profit").Value,
            YtdCapital = reader.ReadDecimal(body, "ytd_capital").Value,
            EstimatedAmount = reader.ReadDecimal(body, "estimated_amount").Value,
            AsOf = reader.ReadDateOnly(body, "as_of").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="CalculateTaxSwissLateCostQuery"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public static Task<CalculateTaxSwissLateCostQuery> LateCostAsync(JsonElement body, IValidator<CalculateTaxSwissLateCostQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = new CalculateTaxSwissLateCostQuery
        {
            TaxYear = reader.ReadInt(body, "tax_year").Value,
            AuthorityLevel = reader.ReadString(body, "authority_level").Value,
            CantonCode = reader.ReadString(body, "canton_code").Value,
            VatMethod = reader.ReadString(body, "vat_method").Value,
            Amount = reader.ReadDecimal(body, "amount").Value,
            DueDate = reader.ReadDateOnly(body, "due_date").Value,
            PaymentDate = reader.ReadDateOnly(body, "payment_date").Value,
        };
        return reader.EnsureTypesAsync(query, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="AttachTaxSwissQrBillCommand"/>.</summary>
    /// <param name="id">The plan.</param>
    /// <param name="installmentId">The installment.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<AttachTaxSwissQrBillCommand> QrBillAsync(Guid id, Guid installmentId, JsonElement body, IValidator<AttachTaxSwissQrBillCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        return reader.EnsureTypesAsync(new AttachTaxSwissQrBillCommand(id, installmentId, reader.ReadString(body, "qr_payload").Value), validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="GenerateTaxSwissPain001Command"/>.</summary>
    /// <param name="id">The plan.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<GenerateTaxSwissPain001Command> Pain001Async(Guid id, JsonElement body, IValidator<GenerateTaxSwissPain001Command> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var items = reader.ReadNullableGuidList(body, "installment_ids").Value;
        var command = new GenerateTaxSwissPain001Command
        {
            Id = id,
            Version = reader.ReadString(body, "version").Value,
            InstallmentIds = items is null ? null : [.. items.Select(i => i ?? Guid.Empty)],
            ExecutionDate = reader.ReadDateOnly(body, "execution_date").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="PayTaxSwissInstallmentCommand"/>.</summary>
    /// <param name="id">The plan.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<PayTaxSwissInstallmentCommand> PaymentAsync(Guid id, JsonElement body, IValidator<PayTaxSwissInstallmentCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new PayTaxSwissInstallmentCommand
        {
            Id = id,
            InstallmentId = reader.ReadGuid(body, "installment_id").Value,
            PaidAmount = reader.ReadDecimal(body, "paid_amount").Value,
            PaymentDate = reader.ReadDateOnly(body, "payment_date").Value,
            QrPayload = reader.ReadString(body, "qr_payload").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static TaxRavvedimentoInput Ravvedimento(JsonFieldReader reader, JsonElement body) => new()
    {
        OriginalTaxCode = reader.ReadString(body, "original_tax_code").Value,
        OriginalTaxAmount = reader.ReadDecimal(body, "original_tax_amount").Value,
        OriginalDueDate = reader.ReadDateOnly(body, "original_due_date").Value,
        PlannedLatePaymentDate = reader.ReadDateOnly(body, "planned_late_payment_date").Value,
        F24Id = reader.ReadGuid(body, "f24_id").Value,
        EntityCode = reader.ReadString(body, "entity_code").Value,
        Installment = reader.ReadString(body, "installment").Value,
        ReferenceNumber = reader.ReadString(body, "reference_number").Value,
        ReferenceYear = reader.ReadString(body, "reference_year").Value,
    };
}
