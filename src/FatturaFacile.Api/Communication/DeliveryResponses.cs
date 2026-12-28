// <copyright file="DeliveryResponses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Communication;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Communication;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Communication;

/// <summary>The answer to a delivery attempt: 201 when logged as sent or simulated, 502 when the provider failed.</summary>
public static class DeliveryResponses
{
    /// <summary>Builds the answer.</summary>
    /// <param name="log">The attempt.</param>
    /// <param name="messages">The localized messages.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answer.</returns>
    public static Task<IActionResult> CreateAsync(DeliveryLogDto log, ResourceMessages messages, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(log);
        ArgumentNullException.ThrowIfNull(messages);
        return CreateCoreAsync(log, messages, cancellationToken);
    }

    private static async Task<IActionResult> CreateCoreAsync(DeliveryLogDto log, ResourceMessages messages, CancellationToken cancellationToken)
    {
        if (string.Equals(log.Status, DeliveryStatuses.Failed, StringComparison.Ordinal))
        {
            var failure = new ApiResponse<DeliveryLogDto>(Success: false, log.Error ?? string.Empty, log);
            return new ObjectResult(failure) { StatusCode = StatusCodes.Status502BadGateway };
        }

        var message = await messages.TranslateAsync("communication.messages.delivery_logged", "Delivery logged.", cancellationToken).ConfigureAwait(false);
        return new ObjectResult(ApiResponse.Created(log, message)) { StatusCode = StatusCodes.Status201Created };
    }
}
