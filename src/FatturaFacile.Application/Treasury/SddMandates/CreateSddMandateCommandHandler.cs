// <copyright file="CreateSddMandateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Common.Validation;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.SddMandates;

/// <summary>Checks the IBAN and the reference and records the consent.</summary>
/// <param name="mandates">The mandates.</param>
/// <param name="store">The mandate reader and log.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateSddMandateCommandHandler(IRepository<SddMandate> mandates, SddMandateStore store, IUnitOfWork unitOfWork) : IRequestHandler<CreateSddMandateCommand, SddMandateDto>
{
    /// <inheritdoc/>
    public Task<SddMandateDto> Handle(CreateSddMandateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SddMandateDto> HandleCoreAsync(CreateSddMandateCommand request, CancellationToken cancellationToken)
    {
        var iban = IbanValidator.Normalize(request.DebtorIban.Value);
        if (!IbanValidator.IsValid(iban))
        {
            throw SddMandateErrors.IbanInvalid();
        }

        var reference = request.MandateReference.Value!.Trim().ToUpperInvariant();
        if (await mandates.AnyAsync(m => m.MandateReference == reference, cancellationToken).ConfigureAwait(false))
        {
            throw SddMandateErrors.ReferenceTaken();
        }

        var mandate = new SddMandate
        {
            CustomerId = request.CustomerId.Value!.Value,
            BankAccountId = request.BankAccountId.Value,
            MandateReference = reference,
            Scheme = request.Scheme.Value!,
            SequenceMode = request.SequenceMode.Value ?? SddSequenceModes.Recurrent,
            SignatureDate = request.SignatureDate.Value!.Value,
            ValidUntil = request.ValidUntil.Value,
            DebtorName = request.DebtorName.Value!.Trim(),
            DebtorIban = iban,
            DebtorBic = request.DebtorBic.Value?.ToUpperInvariant(),
            CreditorIdentifier = request.CreditorIdentifier.Value?.Trim().ToUpperInvariant(),
            NoticeDays = request.NoticeDays.Value ?? 14,
        };
        await mandates.AddAsync(mandate, cancellationToken).ConfigureAwait(false);
        await store.LogAsync(mandate, SddMandateEventTypes.Consent, new { scheme = mandate.Scheme, signature_date = mandate.SignatureDate, debtor_iban = iban }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await store.PresentAsync(mandate, cancellationToken).ConfigureAwait(false);
    }
}
