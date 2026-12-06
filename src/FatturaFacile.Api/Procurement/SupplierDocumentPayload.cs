// <copyright file="SupplierDocumentPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Procurement.Suppliers;
using FluentValidation;

namespace FatturaFacile.Api.Procurement;

/// <summary>
/// The body of the registration of a supplier document: document_type, reference, issued_at, expires_at, is_mandatory,
/// attachment_id and notes.
/// </summary>
public sealed class SupplierDocumentPayload
{
    private readonly JsonFieldReader _reader;
    private readonly SupplierDocumentInput _input;

    private SupplierDocumentPayload(JsonFieldReader reader, SupplierDocumentInput input)
    {
        _reader = reader;
        _input = input;
    }

    /// <summary>
    /// Reads the body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static SupplierDocumentPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var input = new SupplierDocumentInput
        {
            DocumentType = reader.ReadString(body, "document_type"),
            Reference = reader.ReadString(body, "reference"),
            IssuedAt = reader.ReadString(body, "issued_at"),
            ExpiresAt = reader.ReadString(body, "expires_at"),
            IsMandatory = reader.ReadBoolean(body, "is_mandatory"),
            AttachmentId = reader.ReadGuid(body, "attachment_id"),
            Notes = reader.ReadString(body, "notes"),
        };
        return new SupplierDocumentPayload(reader, input);
    }

    /// <summary>
    /// Builds the command once the types and the rules are checked.
    /// </summary>
    /// <param name="supplierId">The supplier of the route.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<AddSupplierDocumentCommand> EnsureAsync(Guid supplierId, IValidator<AddSupplierDocumentCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new AddSupplierDocumentCommand(supplierId, _input), validator, cancellationToken);
}
