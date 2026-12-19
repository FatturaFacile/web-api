// <copyright file="ProposeExtractionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>
/// Handles <see cref="ProposeExtractionCommand"/>: the text of the current version is read first when it was not, then the driver proposes
/// the fields. A file without text gives a failed extraction. The text never leaves the application.
/// </summary>
/// <param name="extractions">The extractions.</param>
/// <param name="jobs">The OCR jobs.</param>
/// <param name="access">Who may do what.</param>
/// <param name="finder">The document finder.</param>
/// <param name="versionFinder">The version finder.</param>
/// <param name="runner">The OCR runner.</param>
/// <param name="driver">The extraction driver.</param>
/// <param name="audit">The audit writer.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ProposeExtractionCommandHandler(
    IRepository<DmsExtraction> extractions,
    IRepository<DmsOcrJob> jobs,
    DmsAccess access,
    DmsDocumentFinder finder,
    DmsVersionFinder versionFinder,
    DmsOcrRunner runner,
    IDmsExtractionDriver driver,
    DmsAudit audit,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ProposeExtractionCommand, DmsExtractionDto>
{
    /// <summary>The reason given when the version has no text to read.</summary>
    public const string NoTextReason = "no_text";

    /// <inheritdoc/>
    public Task<DmsExtractionDto> Handle(ProposeExtractionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DmsExtractionDto> HandleCoreAsync(ProposeExtractionCommand request, CancellationToken cancellationToken)
    {
        var viewer = await access.ViewerAsync(cancellationToken).ConfigureAwait(false);
        var document = await finder.RequireVisibleAsync(request.Id, viewer, cancellationToken).ConfigureAwait(false);
        var version = await versionFinder.RequireCurrentAsync(document, cancellationToken).ConfigureAwait(false);
        var job = (await jobs.ListAsync(j => j.DocumentVersionId == version.Id, cancellationToken).ConfigureAwait(false)).FirstOrDefault(j => string.Equals(j.Status, DmsOcrStatuses.Completed, StringComparison.Ordinal))
            ?? await runner.RunAsync(document, version, cancellationToken).ConfigureAwait(false);
        var extraction = new DmsExtraction { DocumentId = document.Id, DocumentVersionId = version.Id };
        if (string.IsNullOrWhiteSpace(job.TextContent))
        {
            extraction.Status = DmsExtractionStatuses.Failed;
            extraction.Driver = DmsRuleExtractionDriver.DriverName;
            extraction.FailureReason = job.FailureReason ?? NoTextReason;
        }
        else
        {
            var proposal = await driver.ProposeAsync(job.TextContent, cancellationToken).ConfigureAwait(false);
            extraction.Driver = proposal.Driver;
            extraction.ProposedFieldsJson = DmsExtractionJson.Write(proposal.Fields);
        }

        await extractions.AddAsync(extraction, cancellationToken).ConfigureAwait(false);
        await audit.AppendAsync(
            DmsAudit.ExtractionProposed,
            document,
            before: null,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["version"] = version.VersionNumber, ["status"] = extraction.Status, ["driver"] = extraction.Driver },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return DmsExtractionJson.Present(mapper, extraction);
    }
}
