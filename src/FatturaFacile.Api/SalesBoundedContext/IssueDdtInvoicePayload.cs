// <copyright file="IssueDdtInvoicePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.BoundedContext.DdtInvoices;
using FluentValidation;

namespace FatturaFacile.Api.SalesBoundedContext;

/// <summary>
/// The body of the "POST /api/v1/sales-bounded-context/ddt-invoices" request, read field by field so that every type error is reported at once.
/// </summary>
public sealed class IssueDdtInvoicePayload
{
    private readonly JsonFieldReader _reader;
    private readonly IssueDdtInvoiceCommand _command;

    private IssueDdtInvoicePayload(JsonFieldReader reader, IssueDdtInvoiceCommand command)
    {
        _reader = reader;
        _command = command;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static IssueDdtInvoicePayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var command = new IssueDdtInvoiceCommand
        {
            DossierId = reader.ReadGuid(body, "dossier_id"),
            SalesOrderId = reader.ReadGuid(body, "sales_order_id"),
            RelatedDocumentId = reader.ReadGuid(body, "related_document_id"),
            DocumentKind = reader.ReadString(body, "document_kind"),
            DocumentNumber = reader.ReadString(body, "document_number"),
            GroupedDdtNumbers = reader.ReadStringList(body, "grouped_ddt_numbers"),
            IsDropShipping = reader.ReadBoolean(body, "is_drop_shipping"),
            DropShipSupplierName = reader.ReadString(body, "drop_ship_supplier_name"),
            Currency = reader.ReadString(body, "currency"),
            TotalNet = reader.ReadDecimal(body, "total_net"),
            TotalTax = reader.ReadDecimal(body, "total_tax"),
            TaxRate = reader.ReadDecimal(body, "tax_rate"),
            IssueDate = reader.ReadDateOnly(body, "issue_date"),
        };
        return new IssueDdtInvoicePayload(reader, command);
    }

    /// <summary>
    /// Builds the command and fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<IssueDdtInvoiceCommand> EnsureTypesAsync(IValidator<IssueDdtInvoiceCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_command, validator, cancellationToken);
}
