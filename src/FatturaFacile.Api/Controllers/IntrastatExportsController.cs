// <copyright file="IntrastatExportsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Intrastat;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Intrastat;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The files of the INTRASTAT declarations (Laravel "ExportController", module "intrastat").</summary>
/// <param name="mediator">The mediator.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/intrastat/exports")]
[RequireTenantContext]
public sealed class IntrastatExportsController(ISender mediator) : ControllerBase
{
    private const string Module = IntrastatCodesController.Module;

    /// <summary>
    /// Writes the telematic file of the declarations that are listed and downloads it; every declaration must be validated or submitted
    /// and still free of issues. The name of the file is kept as the last export of each declaration. The file must still be signed
    /// before transmission. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpPost("", Name = "intrastat.exports.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [Produces("text/plain", "application/json")]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK, "text/plain")]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<ExportIntrastatDeclarationsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await IntrastatPayload.ExportAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var file = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), "text/plain; charset=US-ASCII", file.FileName);
    }
}
