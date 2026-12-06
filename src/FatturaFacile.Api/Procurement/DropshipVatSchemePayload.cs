// <copyright file="DropshipVatSchemePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Procurement.Dropshipments;
using FluentValidation;

namespace FatturaFacile.Api.Procurement;

/// <summary>
/// The body of the override of the VAT scheme of a dropshipment: vat_scheme and reason.
/// </summary>
public sealed class DropshipVatSchemePayload
{
    private readonly JsonFieldReader _reader;
    private readonly string? _scheme;
    private readonly string? _reason;

    private DropshipVatSchemePayload(JsonFieldReader reader, string? scheme, string? reason)
    {
        _reader = reader;
        _scheme = scheme;
        _reason = reason;
    }

    /// <summary>
    /// Reads the body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static DropshipVatSchemePayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        return new DropshipVatSchemePayload(reader, reader.ReadString(body, "vat_scheme").Value, reader.ReadString(body, "reason").Value);
    }

    /// <summary>
    /// Builds the command once the types and the rules are checked.
    /// </summary>
    /// <param name="id">The dropshipment of the route.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<OverrideDropshipmentVatSchemeCommand> EnsureAsync(Guid id, IValidator<OverrideDropshipmentVatSchemeCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new OverrideDropshipmentVatSchemeCommand(id, _scheme, _reason), validator, cancellationToken);
}
