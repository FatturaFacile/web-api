// <copyright file="CreateMandateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.CollectionRemittances.Common;
using FatturaFacile.Domain.CollectionRemittances;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CollectionRemittances.Mandates;

/// <summary>Handles <see cref="CreateMandateCommand"/>; the reference is generated when not given.</summary>
/// <param name="mandates">The mandates.</param>
/// <param name="store">The mandate reader and rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="time">The clock.</param>
public sealed class CreateMandateCommandHandler(IRepository<DirectDebitMandate> mandates, MandateStore store, IUnitOfWork unitOfWork, TimeProvider time)
    : IRequestHandler<CreateMandateCommand, MandateDto>
{
    /// <inheritdoc/>
    public Task<MandateDto> Handle(CreateMandateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MandateDto> HandleCoreAsync(CreateMandateCommand request, CancellationToken cancellationToken)
    {
        await store.CheckReferencesAsync(request, cancellationToken).ConfigureAwait(false);
        var mandate = new DirectDebitMandate();
        MandateStore.Apply(mandate, request);
        MandateStore.Check(mandate, request.DebtorIsBusiness.HasValue);
        if (request.UniqueMandateReference.Value is { Length: > 0 } reference)
        {
            if (await mandates.AnyAsync(m => m.UniqueMandateReference == reference, cancellationToken).ConfigureAwait(false))
            {
                throw CollectionErrors.ReferenceTaken();
            }

            mandate.UniqueMandateReference = reference;
        }
        else
        {
            mandate.UniqueMandateReference = await NextReferenceAsync(cancellationToken).ConfigureAwait(false);
        }

        await mandates.AddAsync(mandate, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await store.PresentAsync([mandate], cancellationToken).ConfigureAwait(false))[0];
    }

    private async Task<string> NextReferenceAsync(CancellationToken cancellationToken)
    {
        var prefix = "UMR-" + time.GetUtcNow().Year.ToString(CultureInfo.InvariantCulture) + "-";
        var used = (await mandates.ListAsync(m => m.UniqueMandateReference.StartsWith(prefix), cancellationToken).ConfigureAwait(false))
            .Select(m => m.UniqueMandateReference)
            .ToHashSet(StringComparer.Ordinal);
        var next = used.Count;
        string candidate;
        do
        {
            next++;
            candidate = prefix + next.ToString("000000", CultureInfo.InvariantCulture);
        }
        while (used.Contains(candidate));

        return candidate;
    }
}
