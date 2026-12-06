// <copyright file="SbcMarketingTenderCpqController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.SalesBoundedContext;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Sales.BoundedContext.CpqConfigurations;
using FatturaFacile.Application.Sales.BoundedContext.MarketingCampaigns;
using FatturaFacile.Application.Sales.BoundedContext.Tenders;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Marketing campaigns, tenders and technical CPQ configurations (Laravel "MarketingTenderCpqController"), module "sales_bounded_context". Every list uses the grid protocol and every record belongs to the active tenant.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/sales-bounded-context")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SbcMarketingTenderCpqController(ISender mediator, ResourceMessages messages) : SbcControllerBase(mediator, messages)
{
    /// <summary>
    /// Lists the marketing campaign records of the active tenant with the grid protocol.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("marketing-campaigns", Name = "sales-bounded-context.marketing-campaigns.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SbcMarketingCampaignDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> CampaignsIndex(CancellationToken cancellationToken) =>
        ListAsync<SbcMarketingCampaignDto>("sbc_campaign", cancellationToken);

    /// <summary>
    /// Executes an RFM marketing campaign ("POST /api/v1/sales-bounded-context/marketing-campaigns"). Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created record.</returns>
    [HttpPost("marketing-campaigns", Name = "sales-bounded-context.marketing-campaigns.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SbcMarketingCampaignDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CampaignsStore([FromBody] JsonElement body, [FromServices] IValidator<ExecuteMarketingCampaignCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ExecuteMarketingCampaignPayload.Parse(body).EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(await Mediator.Send(command, cancellationToken).ConfigureAwait(false), "sbc_campaign", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the public or private tender records of the active tenant with the grid protocol.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("tenders", Name = "sales-bounded-context.tenders.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SbcPublicPrivateTenderDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> TendersIndex(CancellationToken cancellationToken) =>
        ListAsync<SbcPublicPrivateTenderDto>("sbc_tender", cancellationToken);

    /// <summary>
    /// Submits a public or private tender bid ("POST /api/v1/sales-bounded-context/tenders"). Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created record.</returns>
    [HttpPost("tenders", Name = "sales-bounded-context.tenders.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SbcPublicPrivateTenderDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> TendersStore([FromBody] JsonElement body, [FromServices] IValidator<StorePublicPrivateTenderCommand> validator, CancellationToken cancellationToken)
    {
        var command = await StorePublicPrivateTenderPayload.Parse(body).EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(await Mediator.Send(command, cancellationToken).ConfigureAwait(false), "sbc_tender", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Converts a tender into a framework agreement with its CIG and CUP codes; a tender already converted is returned as it is. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The identifier of the record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated record.</returns>
    [HttpPost("tenders/{id:guid}/convert-contract", Name = "sales-bounded-context.tenders.convert-contract")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SbcPublicPrivateTenderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> TendersConvertContract(Guid id, CancellationToken cancellationToken)
    {
        var command = new ConvertTenderToContractCommand(id);
        return await UpdatedAsync(await Mediator.Send(command, cancellationToken).ConfigureAwait(false), "sbc_tender", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the technical CPQ configuration records of the active tenant with the grid protocol.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("cpq-configurations", Name = "sales-bounded-context.cpq-configurations.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SbcCpqConfigurationDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> CpqConfigurationsIndex(CancellationToken cancellationToken) =>
        ListAsync<SbcCpqConfigurationDto>("sbc_cpq_configuration", cancellationToken);

    /// <summary>
    /// Configures a technical product and explodes its super bill of materials ("POST /api/v1/sales-bounded-context/cpq-configurations"). Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created record.</returns>
    [HttpPost("cpq-configurations", Name = "sales-bounded-context.cpq-configurations.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SbcCpqConfigurationDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CpqConfigurationsStore([FromBody] JsonElement body, [FromServices] IValidator<ConfigureTechnicalCpqBomCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ConfigureTechnicalCpqBomPayload.Parse(body).EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(await Mediator.Send(command, cancellationToken).ConfigureAwait(false), "sbc_cpq_configuration", cancellationToken).ConfigureAwait(false);
    }
}
