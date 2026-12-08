// <copyright file="EbillLookupPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.SwissEbill.Participants;
using FluentValidation;

namespace FatturaFacile.Api.SwissEbill;

/// <summary>
/// The fields of a participant lookup.
/// </summary>
public sealed class EbillLookupPayload
{
    private readonly JsonFieldReader _reader;

    private EbillLookupPayload(JsonFieldReader reader, LookupEbillParticipantQuery query)
    {
        _reader = reader;
        Query = query;
    }

    /// <summary>
    /// Gets the query read from the body.
    /// </summary>
    public LookupEbillParticipantQuery Query { get; }

    /// <summary>
    /// Reads the payload from a JSON body. "customer_id" is checked for its format only.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static EbillLookupPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        _ = reader.ReadGuid(body, "customer_id");
        var query = new LookupEbillParticipantQuery
        {
            LookupType = reader.ReadString(body, "lookup_type").Value,
            LookupValue = reader.ReadString(body, "lookup_value").Value,
            ForceRefresh = reader.ReadBoolean(body, "force_refresh").Value ?? false,
        };
        return new EbillLookupPayload(reader, query);
    }

    /// <summary>
    /// Fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public Task<LookupEbillParticipantQuery> EnsureTypesAsync(IValidator<LookupEbillParticipantQuery> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(Query, validator, cancellationToken);
}
