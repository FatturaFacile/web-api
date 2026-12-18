// <copyright file="HumanCapitalPayslipsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.HumanResources;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.HumanResources.ChangeRequests;
using FatturaFacile.Application.HumanResources.Deliveries;
using FatturaFacile.Application.HumanResources.Dossier;
using FatturaFacile.Application.HumanResources.Payslips;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.HumanResources;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Payslip batches, delivered documents and the review of employee change requests.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/hcm")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class HumanCapitalPayslipsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "hr";

    /// <summary>Lists the payslip batches. Needs access to pay data.</summary>
    /// <param name="cancellationToken">cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpGet("payslip-batches", Name = "hcm.payslip-batches.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PayslipBatchDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Batches(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListPayslipBatchesQuery(GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("hr.message.payslip_batches", "Payslip batches", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Splits a cumulative payroll PDF. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="upload">The uploaded file.</param>
    /// <param name="validator">validator.</param>
    /// <param name="cancellationToken">cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpPost("payslip-batches/split-and-publish", Name = "hcm.payslip-batches.split-and-publish")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [Consumes("multipart/form-data")]
    [ProducesResponseType<ApiResponse<PayslipBatchDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage("Security", "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)", Justification = "Every unsafe request is checked by the CsrfProtectionMiddleware before routing.")]
    public async Task<IActionResult> Split([FromForm(Name = "file")] IFormFile? upload, [FromServices] IValidator<SplitPayslipsCommand> validator, CancellationToken cancellationToken)
    {
        var form = await Request.ReadFormAsync(cancellationToken).ConfigureAwait(false);
        var command = await HrPayslipPayload.SplitAsync(upload, form, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("hr.message.payslips_published", "Payslips published", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Reads a payslip batch with its documents. Needs access to pay data.</summary>
    /// <param name="id">id.</param>
    /// <param name="cancellationToken">cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpGet("payslip-batches/{id:guid}", Name = "hcm.payslip-batches.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<PayslipBatchDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Batch(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetPayslipBatchQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("hr.message.payslip_batches", "Payslip batches", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Gives an unrecognised page to an employee. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">id.</param>
    /// <param name="body">body.</param>
    /// <param name="validator">validator.</param>
    /// <param name="cancellationToken">cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpPost("payslip-batches/{id:guid}/assign-unmatched", Name = "hcm.payslip-batches.assign-unmatched")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DocumentDeliveryDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Assign(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<AssignUnmatchedPageCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrPayslipPayload.AssignAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("hr.message.payslip_page_assigned", "Page assigned", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Opens a delivered document: the own one, or any with access to pay data.</summary>
    /// <param name="id">id.</param>
    /// <param name="cancellationToken">cancellationToken.</param>
    /// <returns>The file.</returns>
    [HttpGet("documents/{id:guid}/view", Name = "hcm.documents.view")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<IActionResult> ViewDocument(Guid id, CancellationToken cancellationToken) => OpenAsync(id, DocumentAccessActions.Viewed, cancellationToken);

    /// <summary>Downloads a delivered document: the own one, or any with access to pay data.</summary>
    /// <param name="id">id.</param>
    /// <param name="cancellationToken">cancellationToken.</param>
    /// <returns>The file.</returns>
    [HttpGet("documents/{id:guid}/download", Name = "hcm.documents.download")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<IActionResult> DownloadDocument(Guid id, CancellationToken cancellationToken) => OpenAsync(id, DocumentAccessActions.Downloaded, cancellationToken);

    /// <summary>Reads the delivery proof of a document.</summary>
    /// <param name="id">id.</param>
    /// <param name="cancellationToken">cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpGet("documents/{id:guid}/delivery-proof", Name = "hcm.documents.delivery-proof")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<DeliveryProofDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeliveryProof(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetDeliveryProofQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("hr.message.delivery_proof", "Delivery proof", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the change requests of the employees. Needs access to personal data.</summary>
    /// <param name="cancellationToken">cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpGet("change-requests", Name = "hcm.change-requests.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ProfileChangeRequestDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ChangeRequests(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListChangeRequestsQuery(GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("hr.message.change_requests", "Change requests", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Approves or rejects a change request.</summary>
    /// <param name="id">id.</param>
    /// <param name="body">body.</param>
    /// <param name="validator">validator.</param>
    /// <param name="cancellationToken">cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpPost("change-requests/{id:guid}/review", Name = "hcm.change-requests.review")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ProfileChangeRequestDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Review(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ReviewChangeRequestCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrPayslipPayload.ReviewAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("hr.message.change_request_reviewed", "Change request reviewed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> OpenAsync(Guid id, string action, CancellationToken cancellationToken)
    {
        var agent = Request.Headers.UserAgent.ToString();
        var query = new OpenDeliveryQuery(id, action, HttpContext.Connection.RemoteIpAddress?.ToString(), agent.Length > 0 ? agent : null);
        var file = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return this.HrFile(file, string.Equals(action, DocumentAccessActions.Viewed, StringComparison.Ordinal));
    }
}
