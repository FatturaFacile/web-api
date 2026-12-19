// <copyright file="GetCandidateCvQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Documents;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Handles <see cref="GetCandidateCvQuery"/>: an erased candidate, a missing CV and a missing file are all "not found".</summary>
/// <param name="finder">Finds the application.</param>
/// <param name="files">Reads the CV.</param>
public sealed class GetCandidateCvQueryHandler(CandidateFinder finder, IHrDocumentFileStore files) : IRequestHandler<GetCandidateCvQuery, EmployeeDocumentContent>
{
    private const string FallbackContentType = "application/octet-stream";

    /// <inheritdoc/>
    public Task<EmployeeDocumentContent> Handle(GetCandidateCvQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EmployeeDocumentContent> HandleCoreAsync(GetCandidateCvQuery request, CancellationToken cancellationToken)
    {
        var application = await finder.FindAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (application.AnonymizedAt is not null || application.CvStorageKey is null)
        {
            throw CandidateErrors.CvNotFound();
        }

        var content = await files.ReadAsync(application.CvStorageKey, cancellationToken).ConfigureAwait(false) ?? throw CandidateErrors.CvNotFound();
        return new EmployeeDocumentContent(application.CvOriginalName ?? "cv", application.CvMimeType ?? FallbackContentType, content);
    }
}
