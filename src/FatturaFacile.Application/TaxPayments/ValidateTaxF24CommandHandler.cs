// <copyright file="ValidateTaxF24CommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TaxPayments;
using MediatR;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Handles <see cref="ValidateTaxF24Command"/>; an exported delegation is returned unchanged.</summary>
/// <param name="store">The delegations.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ValidateTaxF24CommandHandler(TaxF24Store store, IUnitOfWork unitOfWork) : IRequestHandler<ValidateTaxF24Command, TaxF24ValidationDto>
{
    /// <inheritdoc/>
    public Task<TaxF24ValidationDto> Handle(ValidateTaxF24Command request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TaxF24ValidationDto> HandleCoreAsync(ValidateTaxF24Command request, CancellationToken cancellationToken)
    {
        var delegation = await store.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var rows = await store.LinesOfAsync(delegation.Id, cancellationToken).ConfigureAwait(false);
        IReadOnlyList<TaxF24IssueDto> issues = [];
        if (TaxF24Statuses.IsEditable(delegation.Status))
        {
            issues = await store.CheckAsync(delegation, rows, cancellationToken).ConfigureAwait(false);
            if (delegation.TaxpayerFiscalCode.Length == 0)
            {
                issues = [.. issues, TaxF24Rules.Issue("taxpayer_fiscal_code", "F24_PROFILE_FISCAL_CODE")];
            }

            delegation.Status = issues.Count == 0 ? TaxF24Statuses.Validated : TaxF24Statuses.Draft;
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return new TaxF24ValidationDto(store.Present(delegation, rows), issues, issues.Count == 0);
    }
}
