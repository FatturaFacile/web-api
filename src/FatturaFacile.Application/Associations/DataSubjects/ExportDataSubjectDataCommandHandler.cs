// <copyright file="ExportDataSubjectDataCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Privacy.Compliance.Subjects;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.DataSubjects;

/// <summary>Handles <see cref="ExportDataSubjectDataCommand"/>.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="requests">The requests.</param>
/// <param name="members">The people.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="fees">The fees.</param>
/// <param name="receipts">The receipts.</param>
/// <param name="consents">The consents.</param>
/// <param name="accessLog">The access log.</param>
/// <param name="protector">The field protection.</param>
/// <param name="unitOfWork">The unit of work.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class ExportDataSubjectDataCommandHandler(
    AssociationCapabilityGate gate,
    DataSubjectRequests requests,
    IRepository<AssociationMember> members,
    IRepository<Contact> contacts,
    IRepository<AssociationMembership> memberships,
    IRepository<AssociationFeeAssignment> fees,
    IRepository<AssociationReceipt> receipts,
    IRepository<AssociationConsent> consents,
    SensitiveAccessLogger accessLog,
    ISecretProtector protector,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ExportDataSubjectDataCommand, DataSubjectExportDto>
{
    /// <summary>The kind of subject written to the access log.</summary>
    public const string SubjectType = "association_member";

    /// <inheritdoc/>
    public Task<DataSubjectExportDto> Handle(ExportDataSubjectDataCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DataSubjectExportDto> HandleCoreAsync(ExportDataSubjectDataCommand request, CancellationToken cancellationToken)
    {
        await gate.RequirePrivacyAsync(cancellationToken).ConfigureAwait(false);
        var entry = await requests.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var member = (entry.MemberId is { } memberId ? await members.GetByIdAsync(memberId, cancellationToken).ConfigureAwait(false) : null)
            ?? throw AssociationErrors.NotFound("The request is not linked to a person.");
        var contact = await contacts.GetByIdAsync(member.ContactId, cancellationToken).ConfigureAwait(false);
        var health = await gate.CanSeeHealthAsync(cancellationToken).ConfigureAwait(false);
        var custom = protector.Reveal(member.CustomFieldsProtected);
        var person = new ExportedPersonDto
        {
            FirstName = contact?.FirstName,
            LastName = contact?.LastName,
            Email = contact?.Email,
            Phone = contact?.Phone,
            TaxCode = protector.Reveal(member.TaxCodeProtected),
            BirthDate = protector.Reveal(member.BirthDateProtected),
            BirthPlace = protector.Reveal(member.BirthPlaceProtected),
            Gender = protector.Reveal(member.GenderProtected),
            JoinedOn = member.JoinedOn,
            CustomFields = string.IsNullOrWhiteSpace(custom) ? null : JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(custom),
            HealthNotes = health ? protector.Reveal(member.HealthNotesProtected) : null,
            Allergies = health ? protector.Reveal(member.AllergiesProtected) : null,
        };
        var id = member.Id;
        var joined = await memberships.ListAsync(m => m.MemberId == id, cancellationToken).ConfigureAwait(false);
        var due = await fees.ListAsync(f => f.MemberId == id, cancellationToken).ConfigureAwait(false);
        var issued = await receipts.ListAsync(r => r.MemberId == id, cancellationToken).ConfigureAwait(false);
        var given = await consents.ListAsync(c => c.MemberId == id, cancellationToken).ConfigureAwait(false);
        var export = new DataSubjectExportDto(
            person,
            [.. joined.OrderBy(m => m.ValidFrom).Select(m => new ExportedMembershipDto(m.CardNumber, m.Status, m.ValidFrom, m.ValidTo))],
            [.. due.OrderBy(f => f.StartsOn).Select(f => new ExportedFeeDto(f.Description, f.NetAmount, f.StartsOn, f.EndsOn))],
            [.. issued.OrderBy(r => r.IssuedOn).Select(r => new ExportedReceiptDto(r.Number, r.IssuedOn, r.Amount, r.Description))],
            [.. given.OrderBy(c => c.GivenAt).Select(c => new ExportedConsentDto(c.Purpose, c.Method, c.TextVersion, c.GivenAt, c.WithdrawnAt))]);
        var action = string.Equals(entry.Kind, "portability", StringComparison.Ordinal) ? SensitiveAccessLogger.PortabilityExportAction : SensitiveAccessLogger.ExportAction;
        await accessLog.RecordAsync(SubjectType, id.ToString(), SensitiveAccessLogger.ExportCategory, action, request.IpAddress, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return export;
    }
}
