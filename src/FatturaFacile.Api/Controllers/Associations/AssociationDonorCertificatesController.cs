// <copyright file="AssociationDonorCertificatesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Associations.DonorCertificates;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>The annual donor certificates and the communication of the donations.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/associations/nonprofit")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AssociationDonorCertificatesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "associations";

    /// <summary>Lists the issued certificates (grid protocol).</summary>
    /// <param name="year">The year filter.</param>
    /// <param name="donorId">The donor filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("certificates", Name = "associations.nonprofit.certificates.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<DonorCertificateDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index([FromQuery] int? year, [FromQuery(Name = "donor_id")] Guid? donorId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListDonorCertificatesQuery(GridRequestReader.Read(Request.Query), year, donorId), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("associations.messages.donor_certificates_loaded", "Certificates retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Previews the certificates of a year.</summary>
    /// <param name="year">The year.</param>
    /// <param name="donorId">The donor filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("certificates/preview", Name = "associations.nonprofit.certificates.preview")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<DonorCertificatePreviewDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Preview([FromQuery] int? year, [FromQuery(Name = "donor_id")] Guid? donorId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new PreviewDonorCertificatesQuery(year, donorId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.donor_certificates_previewed", "Preview retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Issues the certificates of a year.</summary>
    /// <param name="payload">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("certificates", Name = "associations.nonprofit.certificates.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<GeneratedDonorCertificatesDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Generate([FromBody] GenerateAssociationDonorCertificatesPayload payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return GenerateCoreAsync(payload, cancellationToken);
    }

    /// <summary>Prints a certificate.</summary>
    /// <param name="id">The certificate.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("certificates/{id:guid}/pdf", Name = "associations.nonprofit.certificates.pdf")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Pdf(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetDonorCertificatePdfQuery(id), cancellationToken).ConfigureAwait(false);
        return File(result.Content.ToArray(), result.ContentType, result.FileName);
    }

    /// <summary>Cancels a certificate; its donations can be certified again.</summary>
    /// <param name="id">The certificate.</param>
    /// <param name="payload">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("certificates/{id:guid}/cancel", Name = "associations.nonprofit.certificates.cancel")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DonorCertificateDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Cancel(Guid id, [FromBody] CancelAssociationDonorCertificatePayload payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return CancelCoreAsync(id, payload, cancellationToken);
    }

    /// <summary>The annual communication of the liberal donations to the Agenzia delle Entrate (Italy) as XML.</summary>
    /// <param name="year">The year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("ade-donations/{year:int}", Name = "associations.nonprofit.ade-donations")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> AdeDonations(int year, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ExportAdeDonationsQuery(year), cancellationToken).ConfigureAwait(false);
        Response.Headers["X-Donors"] = result.Donors.ToString(CultureInfo.InvariantCulture);
        Response.Headers["X-Donations"] = result.Donations.ToString(CultureInfo.InvariantCulture);
        Response.Headers["X-Excluded"] = result.Excluded.ToString(CultureInfo.InvariantCulture);
        return File(result.File.Content.ToArray(), result.File.ContentType, result.File.FileName);
    }

    private async Task<IActionResult> GenerateCoreAsync(GenerateAssociationDonorCertificatesPayload payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GenerateDonorCertificatesCommand(payload.Year, payload.DonorIds, payload.IssuedOn), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.donor_certificates_issued", "Certificates issued", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> CancelCoreAsync(Guid id, CancelAssociationDonorCertificatePayload payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CancelDonorCertificateCommand(id, payload.Reason), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.donor_certificate_cancelled", "Certificate cancelled", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
