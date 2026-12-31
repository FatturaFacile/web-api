// <copyright file="CustomsAssessmentsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Customs;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Customs.Assessments;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The archive of the assessment decisions and their ledger posting (Laravel "AssessmentDecisionController" and
/// "CustomsLedgerController", module "customs").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/customs")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CustomsAssessmentsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = CustomsSettingsController.Module;
    private const string Decisions = "assessment-decisions";

    /// <summary>Searches the archive.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet(Decisions, Name = "customs.assessments.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CustomsAssessmentDecisionDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var request = new ListCustomsAssessmentsQuery(
            query.ReadText("mrn"),
            query.ReadText("document_type"),
            query.ReadText("direction"),
            query.ReadDate("date_from"),
            query.ReadDate("date_to"),
            GridRequestReader.Read(Request.Query));
        var result = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        return await result.ToResponseAsync(messages, "customs.message.assessments_listed", "Assessment decisions retrieved.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Archives a decision file (multipart fields "xml" and optionally "pdf").</summary>
    /// <param name="xml">The decision or the signed message.</param>
    /// <param name="pdf">The PDF.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response, 201 for a new decision.</returns>
    [HttpPost(Decisions + "/upload", Name = "customs.assessments.upload")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(UploadCustomsAssessmentCommand.MaxXmlBytes + UploadCustomsAssessmentCommand.MaxPdfBytes + 1_048_576)]
    [ProducesResponseType<ApiResponse<CustomsAssessmentDecisionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType<ApiResponse<CustomsAssessmentDecisionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage("Security", "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)", Justification = "Every unsafe request is checked by the CsrfProtectionMiddleware before routing.")]
    [SuppressMessage("Security", "S5693:Limit the content length of HTTP requests", Justification = "Decision files of up to 24 MiB are accepted; the request stays limited just above that.")]
    public async Task<IActionResult> Upload(IFormFile? xml, IFormFile? pdf, CancellationToken cancellationToken)
    {
        var content = await ReadAsync(xml, UploadCustomsAssessmentCommand.MaxXmlBytes, cancellationToken).ConfigureAwait(false);
        var copy = pdf is null ? null : (ReadOnlyMemory<byte>?)await ReadAsync(pdf, UploadCustomsAssessmentCommand.MaxPdfBytes, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(new UploadCustomsAssessmentCommand(content, copy), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("customs.message.assessment_archived", "Assessment decision archived.", cancellationToken).ConfigureAwait(false);
        return result.IsNew
            ? StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result.Decision, message))
            : Ok(ApiResponse.Success(result.Decision, message));
    }

    /// <summary>Downloads now what the channel issued in a period. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost(Decisions + "/retrieve", Name = "customs.assessments.retrieve")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CustomsRetrievalRunDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Retrieve([FromBody] JsonElement body, [FromServices] IValidator<RetrieveCustomsAssessmentsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CustomsAssessmentPayload.RetrieveAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await SuccessAsync(result, "customs.message.assessments_retrieved", "Retrieval finished.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Gets the daily control list.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet(Decisions + "/control-list", Name = "customs.assessments.control-list")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<CustomsControlListDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> ControlList(CancellationToken cancellationToken)
    {
        var query = new GetCustomsControlListQuery(new QueryReader(Request.Query).ReadDate("date"));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return await SuccessAsync(result, "customs.message.control_list_loaded", "Control list retrieved.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Gets the totals by month, direction and document type.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet(Decisions + "/statistics", Name = "customs.assessments.statistics")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CustomsStatisticsRowDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Statistics(CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var request = new GetCustomsStatisticsQuery(query.ReadDate("date_from"), query.ReadDate("date_to"));
        var result = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        return await SuccessAsync(result, "customs.message.statistics_loaded", "Assessment statistics retrieved.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists the retrieval runs, newest first.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet(Decisions + "/retrieval-runs", Name = "customs.assessments.retrieval-runs")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CustomsRetrievalRunDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> RetrievalRuns(CancellationToken cancellationToken)
    {
        var query = new ListCustomsRetrievalRunsQuery(GridRequestReader.Read(Request.Query));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return await result.ToResponseAsync(messages, "customs.message.retrieval_runs_listed", "Retrieval runs retrieved.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Shows a decision with its ledger state.</summary>
    /// <param name="id">The decision.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet(Decisions + "/{id:guid}", Name = "customs.assessments.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<CustomsAssessmentDecisionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCustomsAssessmentQuery(id), cancellationToken).ConfigureAwait(false);
        return await SuccessAsync(result, "customs.message.assessment_loaded", "Assessment decision retrieved.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Downloads the XML; "signed=true" gives the signed message.</summary>
    /// <param name="id">The decision.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet(Decisions + "/{id:guid}/xml", Name = "customs.assessments.xml")]
    [ModuleAccess(Module)]
    [Produces("application/xml")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<IActionResult> Xml(Guid id, CancellationToken cancellationToken)
    {
        var flag = new QueryReader(Request.Query).ReadText("signed");
        var signed = string.Equals(flag, "1", StringComparison.Ordinal) || string.Equals(flag, "true", StringComparison.Ordinal);
        return FileAsync(id, signed ? CustomsAssessmentFileKind.SignedXml : CustomsAssessmentFileKind.Xml, cancellationToken);
    }

    /// <summary>Downloads the PDF of customs, or a readable copy.</summary>
    /// <param name="id">The decision.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet(Decisions + "/{id:guid}/pdf", Name = "customs.assessments.pdf")]
    [ModuleAccess(Module)]
    [Produces("application/pdf")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<IActionResult> Pdf(Guid id, CancellationToken cancellationToken) => FileAsync(id, CustomsAssessmentFileKind.Pdf, cancellationToken);

    /// <summary>Compares the archived files with their hashes.</summary>
    /// <param name="id">The decision.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet(Decisions + "/{id:guid}/integrity", Name = "customs.assessments.integrity")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<CustomsIntegrityDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Integrity(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCustomsAssessmentIntegrityQuery(id), cancellationToken).ConfigureAwait(false);
        return await SuccessAsync(result, "customs.message.integrity_checked", "Integrity check completed.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Posts duty or import VAT to the ledger; finance only.</summary>
    /// <param name="id">The decision.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost(Decisions + "/{id:guid}/post", Name = "customs.assessments.post")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CustomsLedgerPostingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Post(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new PostCustomsAssessmentCommand(id), cancellationToken).ConfigureAwait(false);
        return await SuccessAsync(result, "customs.message.assessment_posted", "Assessment decision posted.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Compares the assessments of a period with the ledger; finance only.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("ledger/reconciliation", Name = "customs.ledger.reconciliation")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<CustomsReconciliationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reconciliation(CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var request = new GetCustomsReconciliationQuery(query.ReadDate("date_from"), query.ReadDate("date_to"));
        var result = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        return await SuccessAsync(result, "customs.message.reconciliation_loaded", "Reconciliation retrieved.", cancellationToken).ConfigureAwait(false);
    }

    private static async Task<byte[]> ReadAsync(IFormFile? file, int limit, CancellationToken cancellationToken)
    {
        if (file is null)
        {
            return [];
        }

        // One byte more than the limit is enough for the validator to refuse the file.
        var buffer = new byte[(int)Math.Min(file.Length, limit + 1L)];
        var stream = file.OpenReadStream();
        await using (stream.ConfigureAwait(false))
        {
            await stream.ReadExactlyAsync(buffer, cancellationToken).ConfigureAwait(false);
        }

        return buffer;
    }

    private async Task<IActionResult> FileAsync(Guid id, CustomsAssessmentFileKind kind, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new GetCustomsAssessmentFileQuery(id, kind), cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    private async Task<IActionResult> SuccessAsync<T>(T result, string key, string fallback, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
