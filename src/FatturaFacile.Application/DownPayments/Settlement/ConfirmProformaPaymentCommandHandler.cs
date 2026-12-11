// <copyright file="ConfirmProformaPaymentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DownPayments.Common;
using MediatR;

namespace FatturaFacile.Application.DownPayments.Settlement;

/// <summary>
/// Handles <see cref="ConfirmProformaPaymentCommand"/> (Laravel "AdvanceEmissionService::convertProforma").
/// </summary>
/// <param name="loader">The loader of the records of the chain.</param>
/// <param name="advances">The emission of advance invoices.</param>
/// <param name="reader">The reader of the graph.</param>
public sealed class ConfirmProformaPaymentCommandHandler(ChainLoader loader, AdvanceEmitter advances, ChainReader reader)
    : IRequestHandler<ConfirmProformaPaymentCommand, ChainDetailDto>
{
    /// <inheritdoc/>
    public Task<ChainDetailDto> Handle(ConfirmProformaPaymentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ChainDetailDto> HandleCoreAsync(ConfirmProformaPaymentCommand command, CancellationToken cancellationToken)
    {
        var chain = await loader.ChainAsync(command.ChainId, cancellationToken).ConfigureAwait(false);
        var link = await loader.LinkAsync(chain, command.LinkId, cancellationToken).ConfigureAwait(false);
        _ = await advances.ConvertProformaAsync(chain, link, new ProformaCollection(command.PaidAt.Value!.Value, command.Reference.Value, command.PaymentMethod.Value), cancellationToken).ConfigureAwait(false);
        return await reader.DetailAsync(chain, cancellationToken).ConfigureAwait(false);
    }
}
