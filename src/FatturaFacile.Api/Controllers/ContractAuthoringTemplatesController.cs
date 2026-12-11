// <copyright file="ContractAuthoringTemplatesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.ContractAuthoring;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Application.ContractAuthoring.Templates;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The contract templates of the contract authoring, module "contracts" (Laravel "ContractTemplateController"): ordered clauses of
/// the library with declared variables, and a preview of the text they assemble into.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/contract-authoring/templates")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ContractAuthoringTemplatesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module that guards the endpoints.</summary>
    public const string Module = ClmClauseTemplatesController.Module;

    /// <summary>Lists the contract templates by name. The legacy filters "status" and "contract_kind" narrow the list.</summary>
    /// <param name="status">The state to keep: draft, active or archived.</param>
    /// <param name="contractKind">The kind of contract to keep: customer or supplier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of templates, or the distinct values of a column.</returns>
    [HttpGet("", Name = "contract-authoring.templates.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ContractTemplateDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(
        [FromQuery(Name = "status")] string? status,
        [FromQuery(Name = "contract_kind")] string? contractKind,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListContractTemplatesQuery(GridRequestReader.Read(Request.Query), new ContractTemplateFilter(status, contractKind)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("contract_authoring.messages.templates_retrieved", "Contract templates", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Creates a template with its variables and its ordered clauses; an active template only holds approved clauses. Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The name, the kind, the state, the variables and the clauses.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the template.</returns>
    [HttpPost("", Name = "contract-authoring.templates.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ContractTemplateDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<SaveContractTemplateCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ContractAuthoringPayload.SaveTemplateAsync(id: null, body, validator, cancellationToken).ConfigureAwait(false);
        var template = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("contract_authoring.messages.template_created", "Contract template created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(template, message));
    }

    /// <summary>Shows a template with its variables and its ordered clauses.</summary>
    /// <param name="id">The template.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The template with its clauses.</returns>
    [HttpGet("{id:guid}", Name = "contract-authoring.templates.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ContractTemplateDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var template = await mediator.Send(new GetContractTemplateQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("contract_authoring.messages.template_retrieved", "Contract template", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(template, message));
    }

    /// <summary>
    /// Changes the fields of a template that are sent; sending clauses replaces the ordered list. Send an "Idempotency-Key" header
    /// to make retries safe.
    /// </summary>
    /// <param name="id">The template.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The saved template.</returns>
    [HttpPut("{id:guid}", Name = "contract-authoring.templates.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ContractTemplateDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveContractTemplateCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ContractAuthoringPayload.SaveTemplateAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var template = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("contract_authoring.messages.template_updated", "Contract template updated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(template, message));
    }

    /// <summary>Deletes a template (a soft delete); the texts that were assembled from it stay unchanged.</summary>
    /// <param name="id">The template.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>204 with no content.</returns>
    [HttpDelete("{id:guid}", Name = "contract-authoring.templates.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteContractTemplateCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>
    /// Assembles the text of an active template with the given variables, optional clauses and fallback ranks without storing
    /// anything. Reading only: it needs no write access.
    /// </summary>
    /// <param name="id">The template.</param>
    /// <param name="body">The variables, the optional clauses to keep and the fallback ranks.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The assembled text.</returns>
    [HttpPost("{id:guid}/preview", Name = "contract-authoring.templates.preview")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ContractTemplatePreviewDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Preview(Guid id, [FromBody] PreviewContractTemplateQuery body, CancellationToken cancellationToken)
    {
        var preview = await mediator.Send(ContractAuthoringBinding.With(body, id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("contract_authoring.messages.template_previewed", "Template preview", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(preview, message));
    }
}
