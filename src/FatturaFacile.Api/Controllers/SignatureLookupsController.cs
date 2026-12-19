// <copyright file="SignatureLookupsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ElectronicSignature;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The values the forms of the signature center need and the policy of a document, module "electronic_signature".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/signatures")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SignatureLookupsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "electronic_signature";

    /// <summary>Reads the allowed values, the capabilities of the providers and the provider configurations and templates that are in use.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("lookups", Name = "signatures.lookups")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<SignatureLookupsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetSignatureLookupsQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("signatures.message.listed", "Signature envelopes loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Reads the policy that applies to a kind of document and an amount: the template that applies as data (or null) and the lowest
    /// tier a document may be signed with as the "minimum_level" meta.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("policy", Name = "signatures.policy")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<SignatureTemplateDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Policy(CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var request = new GetSignaturePolicyQuery(query.ReadText("document_type"), query.ReadDecimal("amount"));
        var result = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("signatures.message.listed", "Signature envelopes loaded.", cancellationToken).ConfigureAwait(false);
        var meta = new Dictionary<string, object?>(StringComparer.Ordinal) { ["minimum_level"] = result.MinimumLevel };
        return Ok(ApiResponse.Success(result.Template, message, meta));
    }
}
