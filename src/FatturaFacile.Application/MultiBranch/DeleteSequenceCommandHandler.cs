// <copyright file="DeleteSequenceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.MultiBranch;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Handles <see cref="DeleteSequenceCommand"/>.</summary>
/// <param name="records">The sequences the user may work on.</param>
/// <param name="sequences">The sequences.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteSequenceCommandHandler(SequenceRecords records, IRepository<SectionalDocumentSequence> sequences, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteSequenceCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteSequenceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteSequenceCommand request, CancellationToken cancellationToken)
    {
        var sequence = await records.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (sequence.CurrentLastNumber > 0)
        {
            throw MultiBranchErrors.SequenceInUse("current_last_number");
        }

        sequences.Remove(sequence);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
