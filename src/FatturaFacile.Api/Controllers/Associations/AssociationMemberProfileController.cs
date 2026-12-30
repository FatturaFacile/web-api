// <copyright file="AssociationMemberProfileController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.Associations.Certificates;
using FatturaFacile.Application.Associations.Credentials;
using FatturaFacile.Application.Associations.Guardians;
using FatturaFacile.Application.Associations.Members;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>What is held on one person: credentials, certificates, documents, fees, guardians, types and offices.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/associations/members/{id:guid}")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AssociationMemberProfileController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "associations";

    /// <summary>Registers a badge for a person.</summary>
    /// <param name="id">The person.</param>
    /// <param name="payload">The badge.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("badges", Name = "associations.members.badges")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CredentialDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Badges(Guid id, [FromBody] RegisterBadgePayload payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return BadgesCoreAsync(id, payload, cancellationToken);
    }

    /// <summary>Issues a new QR, revoking the current one.</summary>
    /// <param name="id">The person.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("qr", Name = "associations.members.qr")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IssuedQrDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Qr(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ReissueQrCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.qr_issued", "New QR issued", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>Lists the certificates of a person (health capability).</summary>
    /// <param name="id">The person.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("certificates", Name = "associations.members.certificates.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CertificateDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Certificates(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListMemberCertificatesQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.certificates_loaded", "Certificates retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Stores a certificate and its scan.</summary>
    /// <param name="id">The person.</param>
    /// <param name="kind">non_competitive or competitive.</param>
    /// <param name="disciplineId">The discipline.</param>
    /// <param name="issuedOn">The day of issue.</param>
    /// <param name="expiresOn">The last day.</param>
    /// <param name="physician">The physician.</param>
    /// <param name="notes">The notes.</param>
    /// <param name="file">The scan.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("certificates", Name = "associations.members.certificates.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The form fields.")]
    [Consumes("multipart/form-data")]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    [ProducesResponseType<ApiResponse<CertificateDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CertificatesStore(Guid id, [FromForm] string? kind, [FromForm(Name = "discipline_id")] string? disciplineId, [FromForm(Name = "issued_on")] string? issuedOn, [FromForm(Name = "expires_on")] string? expiresOn, [FromForm] string? physician, [FromForm] string? notes, IFormFile? file, CancellationToken cancellationToken)
    {
        var content = await ReadAsync(file, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(new StoreCertificateCommand(id, new CertificateFields(kind, disciplineId, issuedOn, expiresOn, physician, notes), file?.FileName, file?.ContentType, content), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.certificate_stored", "Certificate stored", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>Lists the documents of a person.</summary>
    /// <param name="id">The person.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("documents", Name = "associations.members.documents.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<MemberDocumentDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Documents(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListStaffMemberDocumentsQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.documents_loaded", "Documents retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Attaches a document to a person.</summary>
    /// <param name="id">The person.</param>
    /// <param name="title">The title.</param>
    /// <param name="category">The category.</param>
    /// <param name="expiresOn">The expiry.</param>
    /// <param name="visibleToMember">Whether the member sees it.</param>
    /// <param name="file">The file.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("documents", Name = "associations.members.documents.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The form fields.")]
    [Consumes("multipart/form-data")]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    [ProducesResponseType<ApiResponse<MemberDocumentDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> DocumentsStore(Guid id, [FromForm] string? title, [FromForm] string? category, [FromForm(Name = "expires_on")] string? expiresOn, [FromForm(Name = "visible_to_member")] bool visibleToMember, IFormFile? file, CancellationToken cancellationToken)
    {
        var content = await ReadAsync(file, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(new AddStaffMemberDocumentCommand(id, new MemberDocumentFields(title, category, expiresOn, visibleToMember), file?.FileName, file?.ContentType, content), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.document_added", "Document attached", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>Shows the fee state of a person, overall or for a course.</summary>
    /// <param name="id">The person.</param>
    /// <param name="courseId">The course.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("fee-standing", Name = "associations.members.fee-standing")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<FeeStandingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> FeeStanding(Guid id, [FromQuery(Name = "course_id")] Guid? courseId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetFeeStandingQuery(id, courseId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.fee_standing_loaded", "Fee standing retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the guardians of a minor.</summary>
    /// <param name="id">The person.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("guardians", Name = "associations.members.guardians.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<GuardianshipDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Guardians(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListGuardiansQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.guardians_loaded", "Guardians retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Links a guardian to a minor.</summary>
    /// <param name="id">The person.</param>
    /// <param name="payload">The guardian.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("guardians", Name = "associations.members.guardians.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<GuardianshipDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> GuardiansStore(Guid id, [FromBody] GuardianFields payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new LinkGuardianCommand(id, payload), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.guardian_linked", "Guardian linked", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>Gives a registry type to a person.</summary>
    /// <param name="id">The person.</param>
    /// <param name="payload">The assignment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("registry-types", Name = "associations.members.registry-types")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MemberRegistryAssignmentDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> RegistryTypes(Guid id, [FromBody] RegistryTypeAssignmentFields payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new AssignRegistryTypeCommand(id, payload), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.registry_type_assigned", "Registry type assigned", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>Gives an office to a person for a period.</summary>
    /// <param name="id">The person.</param>
    /// <param name="payload">The office.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("social-roles", Name = "associations.members.social-roles")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MemberSocialRoleDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SocialRoles(Guid id, [FromBody] SocialRoleAssignmentFields payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new AssignSocialRoleCommand(id, payload), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.social_role_assigned", "Office assigned", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    private static async Task<ReadOnlyMemory<byte>?> ReadAsync(IFormFile? file, CancellationToken cancellationToken)
    {
        if (file is null)
        {
            return null;
        }

        var buffer = new MemoryStream();
        await using (buffer.ConfigureAwait(false))
        {
            await file.CopyToAsync(buffer, cancellationToken).ConfigureAwait(false);
            return buffer.ToArray();
        }
    }

    private async Task<IActionResult> BadgesCoreAsync(Guid id, RegisterBadgePayload payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RegisterBadgeCommand(id, payload.Uid, payload.ExpiresAt), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.badge_registered", "Badge registered", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }
}
