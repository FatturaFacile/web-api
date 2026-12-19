// <copyright file="RejectExtractionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Handles <see cref="RejectExtractionCommand"/>: only an extraction that waits for a decision can be rejected.</summary>
/// <param name="extractions">The extractions.</param>
/// <param name="access">Who may do what.</param>
/// <param name="finder">The extraction finder.</param>
/// <param name="audit">The audit writer.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RejectExtractionCommandHandler(
    IRepository<DmsExtraction> extractions,
    DmsAccess access,
    DmsExtractionFinder finder,
    DmsAudit audit,
    IMapper mapper,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RejectExtractionCommand, DmsExtractionDto>
{
    /// <inheritdoc/>
    public Task<DmsExtractionDto> Handle(RejectExtractionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DmsExtractionDto> HandleCoreAsync(RejectExtractionCommand request, CancellationToken cancellationToken)
    {
        var viewer = await access.ViewerAsync(cancellationToken).ConfigureAwait(false);
        var (extraction, document) = await finder.RequirePendingAsync(request.Id, viewer, cancellationToken).ConfigureAwait(false);
        extraction.Status = DmsExtractionStatuses.Rejected;
        extraction.DecidedAt = clock.UtcNow;
        extraction.DecidedBy = viewer.UserId;
        extractions.Update(extraction);
        await audit.AppendAsync(
            DmsAudit.ExtractionRejected,
            document,
            before: null,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["extraction"] = extraction.Id },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return DmsExtractionJson.Present(mapper, extraction);
    }
}
