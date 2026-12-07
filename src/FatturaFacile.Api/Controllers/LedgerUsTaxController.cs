// <copyright file="LedgerUsTaxController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Ledger.UsTax;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The US sales tax data of the tenant (Laravel "UsTaxController", module "ledger"): the jurisdictions with their rates, the
/// nexuses, the rate lookup, the tax calculation of a sale and the preload of the state rates. Every call needs the owner, admin
/// or accountant role of the tenant (403 otherwise); reads need the read level of the module, changes the write level. Send an
/// "Idempotency-Key" header to make retries of the writes safe.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(GeneralLedgerModule.Route + "/us-tax")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class LedgerUsTaxController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the jurisdictions with their rates, optionally of one "state".
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The jurisdictions.</returns>
    [HttpGet("jurisdictions", Name = "general-ledger.us-tax.jurisdictions")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<UsTaxJurisdictionDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Jurisdictions(CancellationToken cancellationToken)
    {
        var reader = new LedgerQueryReader(Request.Query);
        var rows = await mediator.Send(new ListUsTaxJurisdictionsQuery(reader.ReadString("state")), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rows));
    }

    /// <summary>
    /// Creates a jurisdiction.
    /// </summary>
    /// <param name="body">The "code", "name", "state", "level" and the "county", "city" or "zip_prefix" the level needs.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The jurisdiction.</returns>
    [HttpPost("jurisdictions", Name = "general-ledger.us-tax.store-jurisdiction")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<UsTaxJurisdictionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreJurisdiction([FromBody] JsonElement body, [FromServices] IValidator<SaveUsTaxJurisdictionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await UsTaxJurisdictionPayload.Parse(body).ToCommandAsync(id: null, validator, cancellationToken).ConfigureAwait(false);
        var jurisdiction = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.us_tax_jurisdiction_created", "Jurisdiction created successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(jurisdiction, message));
    }

    /// <summary>
    /// Updates the supplied fields of a jurisdiction; its state and level never change.
    /// </summary>
    /// <param name="id">The jurisdiction identifier.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The jurisdiction with its rates.</returns>
    [HttpPut("jurisdictions/{id:guid}", Name = "general-ledger.us-tax.update-jurisdiction")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<UsTaxJurisdictionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateJurisdiction(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveUsTaxJurisdictionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await UsTaxJurisdictionPayload.Parse(body).ToCommandAsync(id, validator, cancellationToken).ConfigureAwait(false);
        var jurisdiction = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.us_tax_jurisdiction_updated", "Jurisdiction updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(jurisdiction, message));
    }

    /// <summary>
    /// Deletes a jurisdiction and its rates.
    /// </summary>
    /// <param name="id">The jurisdiction identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An envelope without data.</returns>
    [HttpDelete("jurisdictions/{id:guid}", Name = "general-ledger.us-tax.destroy-jurisdiction")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DestroyJurisdiction(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteUsTaxJurisdictionCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.us_tax_jurisdiction_deleted", "Jurisdiction deleted successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    /// <summary>
    /// Adds a rate to a jurisdiction.
    /// </summary>
    /// <param name="id">The jurisdiction identifier.</param>
    /// <param name="body">The "rate_percent", "effective_from", "effective_to" and "applies_to_shipping".</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rate.</returns>
    [HttpPost("jurisdictions/{id:guid}/rates", Name = "general-ledger.us-tax.store-rate")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<UsTaxRateDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreRate(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveUsTaxRateCommand> validator, CancellationToken cancellationToken)
    {
        var command = await UsTaxRatePayload.Parse(body).ToCommandAsync(id, rateId: null, validator, cancellationToken).ConfigureAwait(false);
        var rate = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.us_tax_rate_created", "Rate created successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(rate, message));
    }

    /// <summary>
    /// Updates the supplied fields of a rate.
    /// </summary>
    /// <param name="id">The rate identifier.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rate.</returns>
    [HttpPut("rates/{id:guid}", Name = "general-ledger.us-tax.update-rate")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<UsTaxRateDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateRate(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveUsTaxRateCommand> validator, CancellationToken cancellationToken)
    {
        var command = await UsTaxRatePayload.Parse(body).ToCommandAsync(jurisdictionId: null, id, validator, cancellationToken).ConfigureAwait(false);
        var rate = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.us_tax_rate_updated", "Rate updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rate, message));
    }

    /// <summary>
    /// Deletes a rate.
    /// </summary>
    /// <param name="id">The rate identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An envelope without data.</returns>
    [HttpDelete("rates/{id:guid}", Name = "general-ledger.us-tax.destroy-rate")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DestroyRate(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteUsTaxRateCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.us_tax_rate_deleted", "Rate deleted successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    /// <summary>
    /// Lists the nexuses of the tenant.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The nexuses.</returns>
    [HttpGet("nexus", Name = "general-ledger.us-tax.nexus")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<UsTaxNexusDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Nexus(CancellationToken cancellationToken)
    {
        var rows = await mediator.Send(new ListUsTaxNexusQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rows));
    }

    /// <summary>
    /// Creates a nexus.
    /// </summary>
    /// <param name="body">The "state", "nexus_type", "established_on", "ended_on", "registration_number" and the thresholds.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The nexus.</returns>
    [HttpPost("nexus", Name = "general-ledger.us-tax.store-nexus")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<UsTaxNexusDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreNexus([FromBody] JsonElement body, [FromServices] IValidator<SaveUsTaxNexusCommand> validator, CancellationToken cancellationToken)
    {
        var command = await UsTaxNexusPayload.Parse(body).ToCommandAsync(id: null, validator, cancellationToken).ConfigureAwait(false);
        var nexus = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.us_tax_nexus_created", "Nexus created successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(nexus, message));
    }

    /// <summary>
    /// Updates the supplied fields of a nexus; its state never changes.
    /// </summary>
    /// <param name="id">The nexus identifier.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The nexus.</returns>
    [HttpPut("nexus/{id:guid}", Name = "general-ledger.us-tax.update-nexus")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<UsTaxNexusDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateNexus(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveUsTaxNexusCommand> validator, CancellationToken cancellationToken)
    {
        var command = await UsTaxNexusPayload.Parse(body).ToCommandAsync(id, validator, cancellationToken).ConfigureAwait(false);
        var nexus = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.us_tax_nexus_updated", "Nexus updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(nexus, message));
    }

    /// <summary>
    /// Deletes a nexus.
    /// </summary>
    /// <param name="id">The nexus identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An envelope without data.</returns>
    [HttpDelete("nexus/{id:guid}", Name = "general-ledger.us-tax.destroy-nexus")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DestroyNexus(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteUsTaxNexusCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.us_tax_nexus_deleted", "Nexus deleted successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    /// <summary>
    /// Calculates the sales tax of a sale: a read, so it needs only the read level of the module.
    /// </summary>
    /// <param name="body">The "state", "taxable_amount" and the optional "date", "shipping_amount", "county", "city", "zip" and "customer_id".</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tax of each jurisdiction and the totals.</returns>
    [HttpPost("calculate", Name = "general-ledger.us-tax.calculate")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<UsTaxCalculationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Calculate([FromBody] JsonElement body, [FromServices] IValidator<CalculateUsSalesTaxQuery> validator, CancellationToken cancellationToken)
    {
        var query = await CalculateUsSalesTaxPayload.Parse(body).ToQueryAsync(validator, cancellationToken).ConfigureAwait(false);
        var calculation = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(calculation));
    }

    /// <summary>
    /// Looks up the rates that apply to a place: "state" or "zip" is required, "county", "city" and "date" are optional.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The jurisdictions and the combined rate.</returns>
    [HttpGet("lookup", Name = "general-ledger.us-tax.lookup")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<UsTaxLookupDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Lookup(CancellationToken cancellationToken)
    {
        var reader = new LedgerQueryReader(Request.Query);
        var query = new LookupUsSalesTaxQuery
        {
            State = reader.ReadString("state"),
            Zip = reader.ReadString("zip"),
            County = reader.ReadString("county"),
            City = reader.ReadString("city"),
            Date = reader.ReadDate("date"),
        };
        reader.ThrowIfInvalid();
        var lookup = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(lookup));
    }

    /// <summary>
    /// Preloads the state level rates of the reference catalog for the given "states", or for every state.
    /// </summary>
    /// <param name="body">The optional list "states".</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The states that were created and the ones that were skipped.</returns>
    [HttpPost("preload", Name = "general-ledger.us-tax.preload")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<UsTaxPreloadDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Preload([FromBody] JsonElement body, [FromServices] IValidator<PreloadUsSalesTaxCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PreloadUsSalesTaxPayload.Parse(body).ToCommandAsync(validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.us_tax_preloaded", "State sales tax rates preloaded successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
