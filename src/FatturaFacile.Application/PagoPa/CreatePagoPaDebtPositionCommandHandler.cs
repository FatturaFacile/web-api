// <copyright file="CreatePagoPaDebtPositionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PagoPa;

/// <summary>Handles <see cref="CreatePagoPaDebtPositionCommand"/>: the position starts as a draft and is published later.</summary>
/// <param name="configs">The configurations.</param>
/// <param name="factory">The factory of the debt positions.</param>
/// <param name="reader">The reader.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreatePagoPaDebtPositionCommandHandler(PagoPaConfigStore configs, PagoPaDebtPositionFactory factory, PagoPaDebtPositionReader reader, IUnitOfWork unitOfWork)
    : IRequestHandler<CreatePagoPaDebtPositionCommand, PagoPaDebtPositionDto>
{
    /// <inheritdoc/>
    public Task<PagoPaDebtPositionDto> Handle(CreatePagoPaDebtPositionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static PagoPaDebtPositionDraft Draft(CreatePagoPaDebtPositionCommand request) => new()
    {
        InvoiceId = request.InvoiceId,
        CustomerId = request.CustomerId,
        DebtorFiscalCode = request.DebtorFiscalCode,
        DebtorFullName = request.DebtorFullName,
        AmountCents = request.AmountCents is { } cents ? (long)cents : null,
        Causale = request.Causale,
        DueDate = request.DueDate,
        ValidityDate = request.ValidityDate,
        Installments = [.. (request.Installments ?? []).Select(i => new PagoPaInstallmentDraft((long)i.AmountCents.Value.GetValueOrDefault(), i.DueDate.Value.GetValueOrDefault()))],
        Splits = [.. (request.Splits ?? []).Select(PagoPaSplits.Normalize)],
    };

    private async Task<PagoPaDebtPositionDto> HandleCoreAsync(CreatePagoPaDebtPositionCommand request, CancellationToken cancellationToken)
    {
        var config = await configs.FindAsync(request.ConfigId.GetValueOrDefault(), cancellationToken).ConfigureAwait(false) ?? throw PagoPaErrors.InvalidConfig();
        var position = await factory.CreateAsync(config, Draft(request), cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.PresentAsync(position, withDetails: true, cancellationToken).ConfigureAwait(false);
    }
}
