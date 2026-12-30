// <copyright file="AllocateNumberCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.MultiBranch;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Primitives;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Handles <see cref="AllocateNumberCommand"/>.</summary>
/// <param name="sequences">The sequences.</param>
/// <param name="branches">The branches.</param>
/// <param name="activities">The separate activities.</param>
/// <param name="allocator">The allocator.</param>
public sealed class AllocateNumberCommandHandler(
    IRepository<SectionalDocumentSequence> sequences,
    IRepository<Branch> branches,
    IRepository<SeparateVatActivityArt36> activities,
    BranchNumberAllocator allocator)
    : IRequestHandler<AllocateNumberCommand, AllocatedNumberDto>
{
    /// <inheritdoc/>
    public Task<AllocatedNumberDto> Handle(AllocateNumberCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static async Task ExistsAsync<T>(IRepository<T> repository, Guid? id, string field, CancellationToken cancellationToken)
        where T : class, IEntity
    {
        if (id is { } value && await repository.GetByIdAsync(value, cancellationToken).ConfigureAwait(false) is null)
        {
            throw RequestValidationException.ForField(field, $"The selected {field.Replace('_', ' ')} is invalid.");
        }
    }

    private async Task<AllocatedNumberDto> HandleCoreAsync(AllocateNumberCommand request, CancellationToken cancellationToken)
    {
        await ExistsAsync(sequences, request.SequenceId, "sequence_id", cancellationToken).ConfigureAwait(false);
        await ExistsAsync(branches, request.BranchId, "branch_id", cancellationToken).ConfigureAwait(false);
        await ExistsAsync(activities, request.SeparateVatActivityArt36Id, "separate_vat_activity_art36_id", cancellationToken).ConfigureAwait(false);
        var date = request.DocumentDate!.Value;
        var sequenceId = request.SequenceId
            ?? await allocator.FindAsync(request.BranchId!.Value, request.DocumentType!, request.FiscalYear ?? date.Year, request.SeparateVatActivityArt36Id, cancellationToken).ConfigureAwait(false);
        return await allocator.AllocateAsync(sequenceId, date, cancellationToken).ConfigureAwait(false);
    }
}
