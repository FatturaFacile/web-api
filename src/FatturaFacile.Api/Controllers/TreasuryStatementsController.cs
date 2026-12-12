// <copyright file="TreasuryStatementsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Banking;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.Treasury;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Treasury.Statements;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The statement imports of the treasury and the saved CSV profiles, module "treasury" (Laravel "StatementImportController"): upload a
/// camt, CBI or CSV statement, and keep the column mappings of the CSV exports of the banks.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/treasury")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class TreasuryStatementsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module that guards the endpoints.</summary>
    public const string Module = TreasuryMovementsController.Module;

    /// <summary>
    /// Imports a bank statement: "file" (xml, txt, cbi, csv or dat, at most 10 MB), "format" (auto, camt053, camt054, cbi or csv),
    /// "auto_reconcile" (true when left out) and, for a CSV, either "csv_profile_id" or a "csv[...]" mapping (account_iban, currency,
    /// delimiter, has_header, date_format, decimal_separator, thousands_separator and csv[columns][field]). Send an "Idempotency-Key"
    /// header to make retries safe.
    /// </summary>
    /// <param name="file">The statement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the summary of the import.</returns>
    [HttpPost("statement-imports", Name = "treasury.statement-imports.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [Consumes("multipart/form-data")]
    [ProducesResponseType<ApiResponse<StatementImportDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Import(IFormFile? file, CancellationToken cancellationToken)
    {
        var content = file is null ? null : await StatementUpload.ReadAsync(file, cancellationToken).ConfigureAwait(false);
        var command = new ImportStatementFileCommand(
            file?.FileName,
            content,
            StatementUpload.ReadAutoReconcile(Request),
            StatementUpload.ReadField(Request, "format"),
            StatementUpload.ReadField(Request, "csv_profile_id"),
            ReadCsv());
        var summary = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.statement_imported", "Bank statement imported successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(summary, message));
    }

    /// <summary>Lists the saved CSV statement profiles by name.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The profiles.</returns>
    [HttpGet("csv-profiles", Name = "treasury.csv-profiles.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CsvProfileDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Profiles(CancellationToken cancellationToken)
    {
        var profiles = await mediator.Send(new ListCsvProfilesQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.csv_profiles_retrieved", "CSV profiles", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(profiles, message));
    }

    /// <summary>Saves the column and delimiter mapping of the CSV statement export of a bank.</summary>
    /// <param name="body">The profile.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the profile.</returns>
    [HttpPost("csv-profiles", Name = "treasury.csv-profiles.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CsvProfileDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreProfile([FromBody] JsonElement body, [FromServices] IValidator<CreateCsvProfileCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TreasuryPayload.CreateCsvProfileAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var profile = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.csv_profile_saved", "CSV profile saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(profile, message));
    }

    /// <summary>Deletes a saved CSV statement profile.</summary>
    /// <param name="id">The profile.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The confirmation message.</returns>
    [HttpDelete("csv-profiles/{id:guid}", Name = "treasury.csv-profiles.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DestroyProfile(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteCsvProfileCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.csv_profile_deleted", "CSV profile deleted", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    private static string? Pick(IFormCollection form, string key) => form.TryGetValue(key, out var value) && value.Count > 0 ? value[0] : null;

    private CsvStatementInput? ReadCsv()
    {
        if (!Request.HasFormContentType)
        {
            return null;
        }

        var form = Request.Form;
        const string Prefix = "csv[columns][";
        var columns = form.Keys
            .Where(k => k.StartsWith(Prefix, StringComparison.Ordinal) && k[^1] == ']')
            .ToDictionary(k => k[Prefix.Length..^1], k => Pick(form, k) ?? string.Empty, StringComparer.Ordinal);
        var scalars = new[] { "account_iban", "currency", "delimiter", "has_header", "date_format", "decimal_separator", "thousands_separator" }
            .Select(name => Pick(form, "csv[" + name + "]"))
            .ToList();
        var mapped = columns.Count == 0 ? null : columns;
        return mapped is null && scalars.TrueForAll(s => s is null)
            ? null
            : new CsvStatementInput(scalars[0], scalars[1], scalars[2], scalars[3], scalars[4], scalars[5], scalars[6], mapped);
    }
}
