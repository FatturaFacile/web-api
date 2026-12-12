// <copyright file="AmendSddMandateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.SddMandates;

/// <summary>Keeps the previous values and logs the amendment.</summary>
/// <param name="mandates">The mandates.</param>
/// <param name="store">The mandate reader and log.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AmendSddMandateCommandHandler(IRepository<SddMandate> mandates, SddMandateStore store, IUnitOfWork unitOfWork) : IRequestHandler<AmendSddMandateCommand, SddMandateDto>
{
    /// <inheritdoc/>
    public Task<SddMandateDto> Handle(AmendSddMandateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SddMandateDto> HandleCoreAsync(AmendSddMandateCommand request, CancellationToken cancellationToken)
    {
        var mandate = await store.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!mandate.IsInForce)
        {
            throw SddMandateErrors.NotInForce();
        }

        var before = new { debtor_iban = mandate.DebtorIban, mandate_reference = mandate.MandateReference, debtor_name = mandate.DebtorName };
        var changes = SddMandateAmendment.Apply(mandate, request);
        if (changes.Count == 0)
        {
            return await store.PresentAsync(mandate, cancellationToken).ConfigureAwait(false);
        }

        if (changes.ContainsKey("mandate_reference"))
        {
            var reference = mandate.MandateReference;
            var id = mandate.Id;
            if (await mandates.AnyAsync(m => m.MandateReference == reference && m.Id != id, cancellationToken).ConfigureAwait(false))
            {
                throw SddMandateErrors.ReferenceTaken();
            }
        }

        // A changed identifier or account has to be aligned with the debtor bank again.
        if (changes.ContainsKey("debtor_iban") || changes.ContainsKey("mandate_reference"))
        {
            mandate.SedaStatus = SddSedaStatuses.NotSent;
        }

        mandate.AmendmentCount++;
        await store.LogAsync(mandate, SddMandateEventTypes.Amended, new { before, changes }, cancellationToken).ConfigureAwait(false);
        mandates.Update(mandate);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await store.PresentAsync(mandate, cancellationToken).ConfigureAwait(false);
    }
}
