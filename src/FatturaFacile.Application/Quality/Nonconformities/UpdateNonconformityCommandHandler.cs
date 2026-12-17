// <copyright file="UpdateNonconformityCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Nonconformities;

/// <summary>Changes an open non-conformity.</summary>
/// <param name="book">The non-conformities.</param>
/// <param name="records">The non-conformity records.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateNonconformityCommandHandler(NonconformityBook book, IRepository<QualityNonconformity> records, IUnitOfWork unitOfWork) : IRequestHandler<UpdateNonconformityCommand, NonconformityDto>
{
    /// <inheritdoc/>
    public Task<NonconformityDto> Handle(UpdateNonconformityCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<NonconformityDto> HandleCoreAsync(UpdateNonconformityCommand request, CancellationToken cancellationToken)
    {
        var record = await book.RequireOpenAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var sent = NonconformityChanges.Apply(record, request).ToList();
        if (request.RootCause.HasValue)
        {
            record.RootCause = request.RootCause.Value;
            sent.Add("root_cause");
        }

        records.Update(record);
        await book.Journal.LogAsync(record, "updated", new Dictionary<string, object?>(StringComparer.Ordinal) { ["fields"] = sent }, from: null, to: null, cancellationToken).ConfigureAwait(false);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(record, cancellationToken).ConfigureAwait(false);
    }
}
