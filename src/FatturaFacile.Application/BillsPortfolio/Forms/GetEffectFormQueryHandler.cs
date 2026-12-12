// <copyright file="GetEffectFormQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.BillsPortfolio.Attachments;
using FatturaFacile.Application.BillsPortfolio.Common;
using FatturaFacile.Domain.BillsPortfolio;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BillsPortfolio.Forms;

/// <summary>Handles <see cref="GetEffectFormQuery"/> (Laravel "BillPrinter::bill").</summary>
/// <param name="effects">The effects.</param>
/// <param name="renderer">The form renderer.</param>
public sealed class GetEffectFormQueryHandler(IRepository<PortfolioEffect> effects, BillFormRenderer renderer) : IRequestHandler<GetEffectFormQuery, ScanFile>
{
    /// <inheritdoc/>
    public Task<ScanFile> Handle(GetEffectFormQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ScanFile> HandleCoreAsync(GetEffectFormQuery request, CancellationToken cancellationToken)
    {
        var effect = await effects.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw BillsPortfolioErrors.EffectNotFound();
        if (EffectTypes.IsCheck(effect.EffectType))
        {
            throw BillsPortfolioErrors.PrintOnlyBills();
        }

        var content = await renderer.RenderAsync(effect, request.Language, cancellationToken).ConfigureAwait(false);
        return new ScanFile("effect-" + effect.ProtocolNumber + ".pdf", "application/pdf", content);
    }
}
