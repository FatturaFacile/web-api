// <copyright file="HrPayslipPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.HumanResources.ChangeRequests;
using FatturaFacile.Application.HumanResources.Payslips;
using FluentValidation;

namespace FatturaFacile.Api.HumanResources;

/// <summary>Reads the bodies of the payslip and change request routes.</summary>
public static class HrPayslipPayload
{
    /// <summary>Reads the form of <see cref="SplitPayslipsCommand"/>.</summary>
    /// <param name="upload">The uploaded file.</param>
    /// <param name="form">The form fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SplitPayslipsCommand> SplitAsync(IFormFile? upload, IFormCollection form, IValidator<SplitPayslipsCommand> validator, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(form);
        return SplitCoreAsync(upload, form, validator, cancellationToken);
    }

    /// <summary>Reads a <see cref="AssignUnmatchedPageCommand"/>.</summary>
    /// <param name="id">The batch.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<AssignUnmatchedPageCommand> AssignAsync(Guid id, JsonElement body, IValidator<AssignUnmatchedPageCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new AssignUnmatchedPageCommand
        {
            BatchId = id,
            EmployeeId = reader.ReadGuid(body, "employee_id"),
            Page = reader.ReadInt(body, "page"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a <see cref="ReviewChangeRequestCommand"/>.</summary>
    /// <param name="id">The request.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ReviewChangeRequestCommand> ReviewAsync(Guid id, JsonElement body, IValidator<ReviewChangeRequestCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ReviewChangeRequestCommand
        {
            Id = id,
            Status = reader.ReadString(body, "status"),
            RejectionReason = reader.ReadString(body, "rejection_reason"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a <see cref="SubmitChangeRequestCommand"/>.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SubmitChangeRequestCommand> SubmitAsync(JsonElement body, IValidator<SubmitChangeRequestCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SubmitChangeRequestCommand
        {
            FieldGroup = reader.ReadString(body, "field_group"),
            ProposedPayload = reader.ReadObject(body, "proposed_payload"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static async Task<SplitPayslipsCommand> SplitCoreAsync(IFormFile? upload, IFormCollection form, IValidator<SplitPayslipsCommand> validator, CancellationToken cancellationToken)
    {
        // Form values are text, so the numbers are converted before the types are checked.
        var values = form.Where(x => x.Value.ToString().Length > 0).ToDictionary(
            x => x.Key,
            x => (string.Equals(x.Key, "period_year", StringComparison.Ordinal) || string.Equals(x.Key, "period_month", StringComparison.Ordinal)) && int.TryParse(x.Value.ToString(), System.Globalization.CultureInfo.InvariantCulture, out var number) ? (object)number : x.Value.ToString(),
            StringComparer.Ordinal);
        var body = JsonSerializer.SerializeToElement(values);
        var reader = new JsonFieldReader();
        var command = new SplitPayslipsCommand
        {
            File = await HrDocumentPayload.ReadFileAsync(upload, cancellationToken).ConfigureAwait(false),
            LegalEntityId = reader.ReadGuid(body, "legal_entity_id"),
            DocumentType = reader.ReadString(body, "document_type"),
            PeriodYear = reader.ReadInt(body, "period_year"),
            PeriodMonth = reader.ReadInt(body, "period_month"),
        };
        return await reader.EnsureTypesAsync(command, validator, cancellationToken).ConfigureAwait(false);
    }
}
