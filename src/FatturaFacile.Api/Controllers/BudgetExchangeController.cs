// <copyright file="BudgetExchangeController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Budgeting.Exchange;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Files in and out of a budget version: import and executive pack, module "budgeting".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/budgeting/versions/{id:guid}")]
[RequireTenantContext]
public sealed class BudgetExchangeController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "budgeting";

    /// <summary>Downloads the import template.</summary>
    /// <param name="id">The version.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The workbook.</returns>
    [HttpGet("import-template", Name = "budgeting.versions.import-template")]
    [ModuleAccess(Module)]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK, BudgetFileDto.ContentType)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Template(Guid id, CancellationToken cancellationToken) =>
        Download(await mediator.Send(new GetBudgetImportTemplateQuery(id), cancellationToken).ConfigureAwait(false));

    /// <summary>Imports an .xlsx or .csv file (multipart: file, mode, validate_only) into a draft version.</summary>
    /// <param name="id">The version.</param>
    /// <param name="file">The file.</param>
    /// <param name="mode">"merge" or "replace".</param>
    /// <param name="validateOnly">"1" or "true" to change nothing.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("import", Name = "budgeting.versions.import")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [Consumes("multipart/form-data")]
    [ProducesResponseType<ApiResponse<BudgetImportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage("Security", "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)", Justification = "Every unsafe request is checked by the CsrfProtectionMiddleware before routing.")]
    public async Task<IActionResult> Import(
        Guid id,
        IFormFile? file,
        [FromForm] string? mode,
        [FromForm(Name = "validate_only")] string? validateOnly,
        CancellationToken cancellationToken)
    {
        ReadOnlyMemory<byte>? content = null;
        if (file is not null)
        {
            // One byte more than the limit is enough for the validator to refuse the file.
            var buffer = new byte[(int)Math.Min(file.Length, BudgetImportFile.MaxBytes + 1L)];
            var stream = file.OpenReadStream();
            await using (stream.ConfigureAwait(false))
            {
                await stream.ReadExactlyAsync(buffer, cancellationToken).ConfigureAwait(false);
            }

            content = buffer;
        }

        var command = new ImportBudgetCommand(id, file?.FileName, content, mode, validateOnly);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("budgetingApi.message.imported", "Budget file processed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the imports of a version.</summary>
    /// <param name="id">The version.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("imports", Name = "budgeting.versions.imports")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<BudgetImportDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Imports(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListBudgetImportsQuery(id, GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("budgetingApi.message.imports", "Budget imports", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Downloads the executive pack; through_period limits the variance sheets.</summary>
    /// <param name="id">The version.</param>
    /// <param name="throughPeriod">The last period, 1 to 12.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The workbook.</returns>
    [HttpGet("executive-pack", Name = "budgeting.versions.executive-pack")]
    [ModuleAccess(Module)]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK, BudgetFileDto.ContentType)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ExecutivePack(Guid id, [FromQuery(Name = "through_period")] string? throughPeriod, CancellationToken cancellationToken) =>
        Download(await mediator.Send(new GetBudgetExecutivePackQuery(id, throughPeriod), cancellationToken).ConfigureAwait(false));

    private FileContentResult Download(BudgetFileDto file) => File(file.Content.ToArray(), BudgetFileDto.ContentType, file.FileName);
}
