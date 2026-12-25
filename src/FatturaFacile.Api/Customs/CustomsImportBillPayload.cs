// <copyright file="CustomsImportBillPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Customs.ImportBills;
using FluentValidation;

namespace FatturaFacile.Api.Customs;

/// <summary>Reads the body of the request of an import bill.</summary>
public static class CustomsImportBillPayload
{
    /// <summary>Reads the body of <see cref="CreateCustomsImportBillCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateCustomsImportBillCommand> BillAsync(JsonElement body, IValidator<CreateCustomsImportBillCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateCustomsImportBillCommand
        {
            BillNumber = reader.ReadString(body, "bill_number"),
            BillDate = reader.ReadDateOnly(body, "bill_date"),
            DeclarationId = reader.ReadGuid(body, "declaration_id"),
            PassiveInvoiceId = reader.ReadGuid(body, "passive_invoice_id"),
            BrokerInvoiceReference = reader.ReadString(body, "broker_invoice_reference"),
            Currency = reader.ReadString(body, "currency"),
            CustomsValue = reader.ReadDecimal(body, "customs_value"),
            DutyAmount = reader.ReadDecimal(body, "duty_amount"),
            AncillaryCosts = reader.ReadDecimal(body, "ancillary_costs"),
            VatRate = reader.ReadDecimal(body, "vat_rate"),
            ImportVatAmount = reader.ReadDecimal(body, "import_vat_amount"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
