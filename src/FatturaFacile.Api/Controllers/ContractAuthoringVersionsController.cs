// <copyright file="ContractAuthoringVersionsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.ContractAuthoring;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Application.ContractAuthoring.Versions;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The versions of the text of a contract (redlining), module "contracts" (Laravel "DocumentVersionController"): edited texts,
/// texts of the counterparty and texts assembled from a template, with the line difference between two of them. The contract
/// kind is "customer" (a service contract) or "supplier" (a framework agreement of procurement).
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/contract-authoring/contracts/{kind:" + ContractKinds.RoutePattern + "}/{id:guid}/versions")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ContractAuthoringVersionsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module that guards the endpoints.</summary>
    public const string Module = ClmClauseTemplatesController.Module;

    /// <summary>Lists the versions of the text of a contract, the newest first, with the number of open review comments.</summary>
    /// <param name="kind">The kind of contract: customer or supplier.</param>
    /// <param name="id">The contract.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of versions, or the distinct values of a column.</returns>
    [HttpGet("", Name = "contract-authoring.versions.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ContractDocumentVersionDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Index(string kind, Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListContractVersionsQuery(kind, id, GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("contract_authoring.messages.versions_retrieved", "Document versions", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Stores an edited text ("source" edit) or the text of the counterparty ("source" counterparty) as the next version; it
    /// joins the open negotiation round. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="kind">The kind of contract: customer or supplier.</param>
    /// <param name="id">The contract.</param>
    /// <param name="body">The text, the source and the notes.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the version.</returns>
    [HttpPost("", Name = "contract-authoring.versions.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ContractDocumentVersionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store(string kind, Guid id, [FromBody] CreateContractVersionCommand body, CancellationToken cancellationToken)
    {
        var version = await mediator.Send(ContractAuthoringBinding.With(body, kind, id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("contract_authoring.messages.version_created", "Document version created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(version, message));
    }

    /// <summary>
    /// Assembles the clauses of an active template (approved clauses only, optional ones on request, fallback wordings by rank)
    /// with the variables and stores the result as the next version. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="kind">The kind of contract: customer or supplier.</param>
    /// <param name="id">The contract.</param>
    /// <param name="body">The template, the variables, the optional clauses to keep and the fallback ranks.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the version.</returns>
    [HttpPost("from-template", Name = "contract-authoring.versions.from-template")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ContractDocumentVersionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> FromTemplate(string kind, Guid id, [FromBody] CreateContractVersionFromTemplateCommand body, CancellationToken cancellationToken)
    {
        var version = await mediator.Send(ContractAuthoringBinding.With(body, kind, id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("contract_authoring.messages.version_created", "Document version created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(version, message));
    }

    /// <summary>Compares two versions of the text of a contract line by line; "from" is the older version.</summary>
    /// <param name="kind">The kind of contract: customer or supplier.</param>
    /// <param name="id">The contract.</param>
    /// <param name="from">The number of the older version.</param>
    /// <param name="to">The number of the newer version.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines of the difference with the counts of added and removed lines.</returns>
    [HttpGet("compare", Name = "contract-authoring.versions.compare")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ContractVersionDiffDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Compare(string kind, Guid id, [FromQuery(Name = "from")] int? from, [FromQuery(Name = "to")] int? to, CancellationToken cancellationToken)
    {
        var diff = await mediator.Send(new CompareContractVersionsQuery(kind, id, from, to), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("contract_authoring.messages.versions_compared", "Document versions compared", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(diff, message));
    }
}
