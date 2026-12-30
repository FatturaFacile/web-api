// <copyright file="StartBulkImportCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BulkOperations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Handles <see cref="StartBulkImportCommand"/>.</summary>
/// <param name="reader">The operations.</param>
/// <param name="operations">The operation table.</param>
/// <param name="source">The file.</param>
/// <param name="runner">The runner.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class StartBulkImportCommandHandler(BulkOperationReader reader, IRepository<BulkOperation> operations, BulkImportSource source, BulkImportRunner runner, IUnitOfWork unitOfWork) : IRequestHandler<StartBulkImportCommand, BulkOperationDto>
{
    /// <inheritdoc/>
    public Task<BulkOperationDto> Handle(StartBulkImportCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BulkOperationDto> HandleCoreAsync(StartBulkImportCommand request, CancellationToken cancellationToken)
    {
        var operation = await reader.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        BulkImportSource.EnsurePending(operation);
        var options = await source.OptionsAsync(operation, request.Input, cancellationToken).ConfigureAwait(false);
        var entity = BulkEntityRegistry.Find(operation.EntityType)!;
        await source.EnsureMappingAsync(entity, options, cancellationToken).ConfigureAwait(false);
        var sheet = await source.ReadAsync(operation, options, cancellationToken).ConfigureAwait(false);

        // The claim locks the row, so a concurrent start fails on the version.
        operation.Status = BulkOperationStatuses.Processing;
        operation.StartedAt = DateTime.UtcNow;
        operation.Version++;
        operations.Update(operation);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        await runner.ClearErrorsAsync(operation.Id, cancellationToken).ConfigureAwait(false);
        var summary = await runner.ImportAsync(operation.Id, entity, options, sheet, cancellationToken).ConfigureAwait(false);

        operation = await reader.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var metadata = BulkJson.Deserialize<BulkOperationMetadata>(operation.MetadataJson);
        metadata.Options = options;
        metadata.Summary = summary;
        operation.MetadataJson = BulkJson.Serialize(metadata);
        operation.Status = BulkOperationStatuses.Completed;
        operation.TotalRows = sheet.Rows.Count;
        operation.ProcessedRows = summary.Processed;
        operation.SuccessRows = summary.Success;
        operation.ErrorRows = summary.Errors;
        operation.DuplicateRows = summary.Duplicates;
        operation.CompletedAt = DateTime.UtcNow;
        operation.Version++;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.PresentAsync(operation, cancellationToken).ConfigureAwait(false);
    }
}
