// <copyright file="MobileReceiptsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Mobile;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Mobile.Common;
using FatturaFacile.Application.Mobile.Receipts;
using FatturaFacile.Application.Responses;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The reading of the expense fields out of the OCR text of a receipt.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/mobile/receipts")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class MobileReceiptsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Extracts the vendor, the date, the total, the VAT and the currency of an Italian or Swiss receipt from the text the app
    /// recognised on the device ("text", 10000 characters at most).
    /// </summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The fields that were found.</returns>
    [HttpPost("parse", Name = "mobile.receipts.parse")]
    [ModuleAccess(MobileModule.Name)]
    [ProducesResponseType<ApiResponse<ReceiptParseResult>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Parse([FromBody] JsonElement body, [FromServices] IValidator<ParseReceiptQuery> validator, CancellationToken cancellationToken)
    {
        var query = await MobileReadPayload.ParseReceiptAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("mobile.messages.receipt_parsed", "Receipt parsed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
