// <copyright file="ConfirmExtractionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Handles <see cref="ConfirmExtractionCommand"/>: only an extraction that waits for a decision can be confirmed.</summary>
/// <param name="extractions">The extractions.</param>
/// <param name="access">Who may do what.</param>
/// <param name="finder">The extraction finder.</param>
/// <param name="audit">The audit writer.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ConfirmExtractionCommandHandler(
    IRepository<DmsExtraction> extractions,
    DmsAccess access,
    DmsExtractionFinder finder,
    DmsAudit audit,
    IMapper mapper,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ConfirmExtractionCommand, DmsExtractionDto>
{
    /// <inheritdoc/>
    public Task<DmsExtractionDto> Handle(ConfirmExtractionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DmsExtractionDto> HandleCoreAsync(ConfirmExtractionCommand request, CancellationToken cancellationToken)
    {
        var viewer = await access.ViewerAsync(cancellationToken).ConfigureAwait(false);
        var (extraction, document) = await finder.RequirePendingAsync(request.Id, viewer, cancellationToken).ConfigureAwait(false);
        var fields = request.Fields!.ToDictionary(p => p.Key.Trim(), p => p.Value?.Trim(), StringComparer.Ordinal);
        extraction.Status = DmsExtractionStatuses.Confirmed;
        extraction.ConfirmedFieldsJson = DmsExtractionJson.Write(fields);
        extraction.DecidedAt = clock.UtcNow;
        extraction.DecidedBy = viewer.UserId;
        extractions.Update(extraction);
        await audit.AppendAsync(
            DmsAudit.ExtractionConfirmed,
            document,
            before: null,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["extraction"] = extraction.Id, ["fields"] = fields.Keys.Order(StringComparer.Ordinal).ToArray() },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return DmsExtractionJson.Present(mapper, extraction);
    }
}
