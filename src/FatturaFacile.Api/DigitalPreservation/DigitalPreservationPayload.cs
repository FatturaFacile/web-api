// <copyright file="DigitalPreservationPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.DigitalPreservation;
using FluentValidation;

namespace FatturaFacile.Api.DigitalPreservation;

/// <summary>Reads the bodies of the requests of the digital preservation batches.</summary>
public static class DigitalPreservationPayload
{
    /// <summary>Reads the body of <see cref="CreatePreservationBatchCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreatePreservationBatchCommand> CreateBatchAsync(JsonElement body, IValidator<CreatePreservationBatchCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreatePreservationBatchCommand(
            reader.ReadString(body, "document_category").Value,
            reader.ReadDateOnly(body, "period_from").Value,
            reader.ReadDateOnly(body, "period_to").Value,
            reader.ReadString(body, "jurisdiction").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
