// <copyright file="CreateChildcareChildCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Handles <see cref="CreateChildcareChildCommand"/>.</summary>
/// <param name="gate">The areas of the module.</param>
/// <param name="children">The children.</param>
/// <param name="writer">The child writer.</param>
/// <param name="presenter">The record presenter.</param>
/// <param name="sequence">The numbering series.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="timeProvider">The clock.</param>
public sealed class CreateChildcareChildCommandHandler(
    ChildcareAccessGate gate,
    IRepository<ChildcareChild> children,
    ChildcareChildWriter writer,
    ChildcareChildPresenter presenter,
    IDocumentSequence sequence,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider)
    : IRequestHandler<CreateChildcareChildCommand, ChildcareChildDto>
{
    private const string Series = "childcare_child";

    /// <inheritdoc/>
    public Task<ChildcareChildDto> Handle(CreateChildcareChildCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ChildcareChildDto> HandleCoreAsync(CreateChildcareChildCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireRecordsAsync(cancellationToken).ConfigureAwait(false);
        var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        await using (transaction.ConfigureAwait(false))
        {
            var child = new ChildcareChild { Status = request.Fields.Status.Or(fallback: null) ?? ChildcareChildStatuses.Active };
            if (string.Equals(child.Status, ChildcareChildStatuses.Active, StringComparison.Ordinal))
            {
                await writer.RequirePlaceAsync(request.Fields.GroupId.Or(fallback: null), child.Id, cancellationToken).ConfigureAwait(false);
            }

            await writer.ApplyAsync(child, request.Fields, cancellationToken).ConfigureAwait(false);
            var number = await sequence.NextAsync(Series, timeProvider.GetUtcNow().UtcDateTime.Year, cancellationToken).ConfigureAwait(false);
            child.ReferenceCode = number.Number;
            await children.AddAsync(child, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
            return await presenter.PresentAsync(child, cancellationToken).ConfigureAwait(false);
        }
    }
}
