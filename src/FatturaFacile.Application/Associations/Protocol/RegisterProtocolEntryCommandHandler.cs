// <copyright file="RegisterProtocolEntryCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using FluentValidation;
using FluentValidation.Results;
using MediatR;

namespace FatturaFacile.Application.Associations.Protocol;

/// <summary>
/// Handles <see cref="RegisterProtocolEntryCommand"/>. The number is taken inside the transaction of the registration, so
/// a failure gives it back and the series of a year keeps no gaps.
/// </summary>
/// <param name="gate">The capability gate.</param>
/// <param name="entries">The protocol entries.</param>
/// <param name="meetings">The meetings.</param>
/// <param name="sequence">The number series.</param>
/// <param name="files">The private file store.</param>
/// <param name="tenants">The active company.</param>
/// <param name="protector">The field protection.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="timeProvider">The clock.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class RegisterProtocolEntryCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationProtocolEntry> entries,
    IRepository<AssociationMeeting> meetings,
    IDocumentSequence sequence,
    IAssociationFileStore files,
    ITenantProvider tenants,
    ISecretProtector protector,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider)
    : IRequestHandler<RegisterProtocolEntryCommand, ProtocolEntryDto>
{
    private const string ProtocolSequence = "association_protocol";

    /// <inheritdoc/>
    public Task<ProtocolEntryDto> Handle(RegisterProtocolEntryCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ProtocolEntryDto> HandleCoreAsync(RegisterProtocolEntryCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireManageAsync(cancellationToken).ConfigureAwait(false);
        var meetingId = AssociationInput.Id(request.MeetingId);
        if (meetingId is { } meeting && !await meetings.AnyAsync(m => m.Id == meeting, cancellationToken).ConfigureAwait(false))
        {
            throw new ValidationException([new ValidationFailure("meeting_id", "The selected value does not exist.")]);
        }

        var registeredOn = AssociationInput.Day(request.RegisteredOn) ?? DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
        var entry = new AssociationProtocolEntry
        {
            Direction = request.Direction!,
            RegisteredOn = registeredOn,
            DocumentDate = AssociationInput.Day(request.DocumentDate),
            CorrespondentProtected = protector.Protect(request.Correspondent!),
            Subject = request.Subject!,
            Category = string.IsNullOrWhiteSpace(request.Category) ? null : request.Category,
            MeetingId = meetingId,
        };
        if (request.Content is { } content)
        {
            (entry.OriginalName, entry.Path) = AssociationInput.Upload(tenants.TenantId, "protocol", request.FileName);
            entry.MimeType = request.ContentType;
            entry.Size = content.Length;
            await files.SaveAsync(entry.Path, content, cancellationToken).ConfigureAwait(false);
        }

        var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        await using var scope = transaction.ConfigureAwait(false);
        var number = await sequence.NextAsync(ProtocolSequence, registeredOn.Year, cancellationToken).ConfigureAwait(false);
        entry.FiscalYear = registeredOn.Year;
        entry.SequentialNumber = number.SequentialNumber;
        entry.Number = string.Create(CultureInfo.InvariantCulture, $"PROT{registeredOn.Year}-{number.SequentialNumber:00000}");
        await entries.AddAsync(entry, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
        return ProtocolEntryMapping.ToDto(entry, protector);
    }
}
