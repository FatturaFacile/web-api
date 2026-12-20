// <copyright file="ListPortalAppointmentsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Domain.Portal;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Portal.Appointments;

/// <summary>
/// Handles <see cref="ListPortalAppointmentsQuery"/>.
/// </summary>
/// <param name="tokenService">The portal token service.</param>
/// <param name="appointments">The portal appointment repository.</param>
public sealed class ListPortalAppointmentsQueryHandler(
    PortalTokenService tokenService,
    IRepository<PortalAppointment> appointments)
    : IRequestHandler<ListPortalAppointmentsQuery, IReadOnlyList<PortalAppointmentDto>>
{
    private static readonly JsonSerializerOptions TechnicianJsonOptions = new(JsonSerializerDefaults.Web);

    /// <inheritdoc/>
    public Task<IReadOnlyList<PortalAppointmentDto>> Handle(ListPortalAppointmentsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IReadOnlyList<PortalAppointmentTechnicianDto> ParseTechnicians(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return [];
        }

        try
        {
            return JsonSerializer.Deserialize<List<PortalAppointmentTechnicianDto>>(json, TechnicianJsonOptions) ?? [];
        }
        catch (JsonException)
        {
            return [];
        }
    }

    private async Task<IReadOnlyList<PortalAppointmentDto>> HandleCoreAsync(ListPortalAppointmentsQuery request, CancellationToken cancellationToken)
    {
        var accessToken = await tokenService.ResolveTokenAsync(request.Token, requiredType: null, cancellationToken).ConfigureAwait(false);
        var scopedId = PortalScopeGuard.GetScopedRecordId(accessToken, "App\\Models\\Appointment", nameof(PortalAppointment), "Appointment");

        _ = await tokenService.LogActivityAsync(
            accessToken,
            "appointments_viewed",
            subjectType: "contact",
            subjectId: accessToken.ContactId,
            client: new PortalClientInfo(request.IpAddress, request.UserAgent),
            cancellationToken: cancellationToken).ConfigureAwait(false);

        var rows = await appointments.ListAsync(
            a => a.ContactId == accessToken.ContactId
                && a.IsPortalVisible
                && (scopedId == null || a.Id == scopedId.Value),
            cancellationToken).ConfigureAwait(false);

        return
        [
            .. rows
                .OrderBy(a => a.StartsAt)
                .Select(a => new PortalAppointmentDto(
                    a.Id,
                    a.AppointmentNumber,
                    a.Title,
                    a.Description,
                    a.StartsAt,
                    a.EndsAt,
                    a.AllDay,
                    a.Address,
                    a.CustomerNotes,
                    a.StatusCode,
                    ParseTechnicians(a.TechniciansJson),
                    a.IsCancelled)),
        ];
    }
}
