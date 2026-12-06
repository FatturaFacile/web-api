// <copyright file="SupplierQualificationPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Procurement.Suppliers;
using FluentValidation;

namespace FatturaFacile.Api.Procurement;

/// <summary>
/// The body of the qualification of a supplier: qualification_status, review_date, over_receipt_tolerance_percent,
/// price_tolerance_percent and notes.
/// </summary>
public sealed class SupplierQualificationPayload
{
    private readonly JsonFieldReader _reader;
    private readonly SupplierQualificationInput _input;

    private SupplierQualificationPayload(JsonFieldReader reader, SupplierQualificationInput input)
    {
        _reader = reader;
        _input = input;
    }

    /// <summary>
    /// Reads the body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static SupplierQualificationPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var input = new SupplierQualificationInput
        {
            QualificationStatus = reader.ReadString(body, "qualification_status"),
            ReviewDate = reader.ReadString(body, "review_date"),
            OverReceiptTolerancePercent = reader.ReadDecimal(body, "over_receipt_tolerance_percent"),
            PriceTolerancePercent = reader.ReadDecimal(body, "price_tolerance_percent"),
            Notes = reader.ReadString(body, "notes"),
        };
        return new SupplierQualificationPayload(reader, input);
    }

    /// <summary>
    /// Builds the command once the types and the rules are checked.
    /// </summary>
    /// <param name="supplierId">The supplier of the route.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<UpdateSupplierQualificationCommand> EnsureAsync(Guid supplierId, IValidator<UpdateSupplierQualificationCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new UpdateSupplierQualificationCommand(supplierId, _input), validator, cancellationToken);
}
