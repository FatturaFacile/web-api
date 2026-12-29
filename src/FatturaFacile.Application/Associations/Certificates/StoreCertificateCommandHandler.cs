// <copyright file="StoreCertificateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using FluentValidation;
using FluentValidation.Results;
using MediatR;

namespace FatturaFacile.Application.Associations.Certificates;

/// <summary>Handles <see cref="StoreCertificateCommand"/>.</summary>
/// <param name="gate">The capabilities.</param>
/// <param name="members">The people.</param>
/// <param name="certificates">The certificates.</param>
/// <param name="disciplines">The disciplines.</param>
/// <param name="files">The private file store.</param>
/// <param name="protector">The field protection.</param>
/// <param name="timeProvider">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class StoreCertificateCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationMember> members,
    IRepository<AssociationMedicalCertificate> certificates,
    IRepository<AssociationDiscipline> disciplines,
    IAssociationFileStore files,
    ISecretProtector protector,
    TimeProvider timeProvider,
    IUnitOfWork unitOfWork)
    : IRequestHandler<StoreCertificateCommand, CertificateDto>
{
    /// <inheritdoc/>
    public Task<CertificateDto> Handle(StoreCertificateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CertificateDto> HandleCoreAsync(StoreCertificateCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireHealthAsync(cancellationToken).ConfigureAwait(false);
        var member = await members.GetByIdAsync(request.MemberId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Member not found.");
        var values = request.Fields;
        var disciplineId = AssociationInput.Id(values.DisciplineId);
        if (disciplineId is { } wanted && !await disciplines.AnyAsync(d => d.Id == wanted, cancellationToken).ConfigureAwait(false))
        {
            throw new ValidationException([new ValidationFailure("discipline_id", "The selected value does not exist.")]);
        }

        var certificate = new AssociationMedicalCertificate
        {
            MemberId = member.Id,
            DisciplineId = disciplineId,
            Kind = values.Kind!,
            IssuedOn = AssociationInput.Day(values.IssuedOn),
            ExpiresOn = AssociationInput.Day(values.ExpiresOn)!.Value,
            PhysicianProtected = protector.Seal(values.Physician),
            NotesProtected = protector.Seal(values.Notes),
        };
        if (request.Content is { } content)
        {
            var (name, path) = AssociationInput.Upload(member.TenantId, $"certificates/{member.Id:N}", request.FileName);
            certificate.OriginalName = name;
            certificate.Path = path;
            certificate.MimeType = request.ContentType;
            await files.SaveAsync(path, content, cancellationToken).ConfigureAwait(false);
        }

        await certificates.AddAsync(certificate, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return CertificateMapping.ToDto(certificate, memberName: null, DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime), protector);
    }
}
