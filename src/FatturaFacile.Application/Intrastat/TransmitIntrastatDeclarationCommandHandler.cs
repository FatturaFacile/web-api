// <copyright file="TransmitIntrastatDeclarationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Intrastat;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Intrastat;

/// <summary>
/// Handles <see cref="TransmitIntrastatDeclarationCommand"/>: the file is built and the attempt is recorded. A declaration with issues
/// is recorded as a failed attempt with the issues as its detail; one without issues is recorded as generated, is marked as validated
/// when it was a draft, and keeps the name of the file as its last export.
/// </summary>
/// <param name="store">The declarations.</param>
/// <param name="transmissions">The transmissions, to add one.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="clock">The clock.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class TransmitIntrastatDeclarationCommandHandler(
    IntrastatDeclarationStore store,
    IRepository<IntrastatTransmission> transmissions,
    IMapper mapper,
    IDateTimeProvider clock,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork)
    : IRequestHandler<TransmitIntrastatDeclarationCommand, IntrastatTransmissionDto>
{
    private const int DetailMax = 1000;
    private const int IssuesInDetail = 5;

    /// <inheritdoc/>
    public Task<IntrastatTransmissionDto> Handle(TransmitIntrastatDeclarationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string DetailOf(IReadOnlyList<IntrastatIssue> issues)
    {
        var shown = string.Join(' ', issues.Take(IssuesInDetail).Select(i => $"{i.Field}: {i.Message}"));
        var more = issues.Count > IssuesInDetail ? " ..." : string.Empty;
        var detail = string.Create(CultureInfo.InvariantCulture, $"{issues.Count} issues. {shown}{more}");
        return detail.Length > DetailMax ? detail[..DetailMax] : detail;
    }

    private async Task<IntrastatTransmissionDto> HandleCoreAsync(TransmitIntrastatDeclarationCommand request, CancellationToken cancellationToken)
    {
        var declaration = await store.RequireEditableAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var lines = await store.LinesOfAsync(declaration.Id, cancellationToken).ConfigureAwait(false);
        var now = clock.UtcNow;
        var issues = IntrastatDeclarationChecker.Check(declaration, lines);
        var file = IntrastatFileBuilder.Build([new IntrastatFileDeclaration(declaration, lines)], request.File, DateOnly.FromDateTime(now));
        var attempt = new IntrastatTransmission
        {
            DeclarationId = declaration.Id,
            Channel = request.TransmissionChannel.Value ?? IntrastatTransmissionChannels.Manual,
            FileName = file.FileName,
            ContentSha256 = file.Sha256,
            AttemptedAt = now,
            AttemptedBy = currentUser.UserId,
        };
        if (issues.Count > 0)
        {
            attempt.Status = IntrastatTransmissionStatuses.Failed;
            attempt.Detail = DetailOf(issues);
        }
        else
        {
            attempt.Status = IntrastatTransmissionStatuses.Generated;
            declaration.LastExportFileName = file.FileName;
            declaration.LastExportedAt = now;
            if (string.Equals(declaration.Status, IntrastatDeclarationStatuses.Draft, StringComparison.Ordinal))
            {
                IntrastatDeclarationStore.MarkValidated(declaration, now);
            }
        }

        await transmissions.AddAsync(attempt, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<IntrastatTransmissionDto>(attempt);
    }
}
