// <copyright file="SaveEnrolmentFormCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text.Json;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.EnrolmentForms;

/// <summary>Handles <see cref="SaveEnrolmentFormCommand"/>.</summary>
/// <param name="gate">The gate.</param>
/// <param name="forms">The forms.</param>
/// <param name="years">The years.</param>
/// <param name="membershipTypes">The membership types.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveEnrolmentFormCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationEnrolmentForm> forms,
    IRepository<AssociationYear> years,
    IRepository<AssociationMembershipType> membershipTypes,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SaveEnrolmentFormCommand, EnrolmentFormDto>
{
    private const string TokenAlphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    /// <inheritdoc/>
    public Task<EnrolmentFormDto> Handle(SaveEnrolmentFormCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static DateTime? AsUtc(DateTime? value) => value switch
    {
        null => null,
        { Kind: DateTimeKind.Unspecified } moment => DateTime.SpecifyKind(moment, DateTimeKind.Utc),
        { } moment => moment.ToUniversalTime(),
    };

    private static void Apply(AssociationEnrolmentForm form, EnrolmentFormFields fields)
    {
        form.Title = fields.Title!;
        form.YearId = fields.YearId!.Value;
        form.MembershipTypeId = fields.MembershipTypeId!.Value;

        if (fields.Has(nameof(EnrolmentFormFields.Description)))
        {
            form.Description = fields.Description;
        }

        if (fields.Has(nameof(EnrolmentFormFields.ApprovalMode)))
        {
            form.ApprovalMode = fields.ApprovalMode!;
        }

        if (fields.Has(nameof(EnrolmentFormFields.IsActive)))
        {
            form.IsActive = fields.IsActive!.Value;
        }

        if (fields.Has(nameof(EnrolmentFormFields.OpensAt)))
        {
            form.OpensAt = AsUtc(fields.OpensAt);
        }

        if (fields.Has(nameof(EnrolmentFormFields.ClosesAt)))
        {
            form.ClosesAt = AsUtc(fields.ClosesAt);
        }

        if (fields.Has(nameof(EnrolmentFormFields.Fields)))
        {
            form.FieldsJson = fields.Fields is null ? null : JsonSerializer.Serialize(fields.Fields, Json);
        }
    }

    private async Task<EnrolmentFormDto> HandleCoreAsync(SaveEnrolmentFormCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireManageAsync(cancellationToken).ConfigureAwait(false);
        var form = request.Id is { } id
            ? await forms.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw AssociationErrors.NotFound("Enrolment form not found.")
            : new AssociationEnrolmentForm { PublicToken = RandomNumberGenerator.GetString(TokenAlphabet, 48) };
        var yearId = request.Fields.YearId!.Value;
        if (!await years.AnyAsync(y => y.Id == yearId, cancellationToken).ConfigureAwait(false))
        {
            throw RequestValidationException.ForField("year_id", "The selected year_id does not exist.");
        }

        var typeId = request.Fields.MembershipTypeId!.Value;
        if (!await membershipTypes.AnyAsync(t => t.Id == typeId, cancellationToken).ConfigureAwait(false))
        {
            throw RequestValidationException.ForField("membership_type_id", "The selected membership_type_id does not exist.");
        }

        Apply(form, request.Fields);
        if (request.Id is null)
        {
            await forms.AddAsync(form, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            forms.Update(form);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return EnrolmentFormMapping.ToDto(form);
    }
}
