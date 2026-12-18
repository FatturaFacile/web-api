// <copyright file="HrOwnLeavePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.HumanResources.SelfService;
using FluentValidation;

namespace FatturaFacile.Api.HumanResources;

/// <summary>Reads the bodies of the own leave endpoints.</summary>
public static class HrOwnLeavePayload
{
    /// <summary>Reads the body of <see cref="SubmitOwnLeaveRequestCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SubmitOwnLeaveRequestCommand> SubmitAsync(JsonElement body, IValidator<SubmitOwnLeaveRequestCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SubmitOwnLeaveRequestCommand
        {
            LeaveTypeId = reader.ReadGuid(body, "leave_type_id"),
            StartDate = reader.ReadDateOnly(body, "start_date"),
            EndDate = reader.ReadDateOnly(body, "end_date"),
            TotalHours = reader.ReadDecimal(body, "total_hours"),
            Reason = reader.ReadString(body, "reason"),
            MedicalCertificateRef = reader.ReadString(body, "medical_certificate_ref"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="CancelOwnLeaveRequestCommand"/>.</summary>
    /// <param name="id">The request.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CancelOwnLeaveRequestCommand> CancelAsync(Guid id, JsonElement body, IValidator<CancelOwnLeaveRequestCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CancelOwnLeaveRequestCommand { Id = id, Reason = reader.ReadString(body, "reason") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
