// <copyright file="CreateTaxVstRefundClaimCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TaxPayments;
using MediatR;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Handles <see cref="CreateTaxVstRefundClaimCommand"/>.</summary>
/// <param name="claims">The claims.</param>
/// <param name="declarations">The declarations.</param>
/// <param name="rules">The fiscal rules.</param>
/// <param name="store">The records.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateTaxVstRefundClaimCommandHandler(IRepository<TaxVstRefundClaim> claims, IRepository<TaxVstDeclaration> declarations, TaxVstRules rules, TaxVstStore store, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateTaxVstRefundClaimCommand, TaxVstRefundClaimDto>
{
    /// <inheritdoc/>
    public Task<TaxVstRefundClaimDto> Handle(CreateTaxVstRefundClaimCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TaxVstRefundClaimDto> HandleCoreAsync(CreateTaxVstRefundClaimCommand request, CancellationToken cancellationToken)
    {
        TaxVstDeclaration? declaration = null;
        if (request.DeclarationId is { } declarationId)
        {
            declaration = await declarations.GetByIdAsync(declarationId, cancellationToken).ConfigureAwait(false);
            if (declaration is null or { IsDeleted: true })
            {
                throw TaxVstErrors.UnknownDeclaration();
            }
        }

        var due = declaration?.DueDate ?? request.DueDate!.Value;
        var gross = TaxVstCalculator.Cents(declaration?.GrossAmount ?? request.GrossIncome!.Value);
        var rate = declaration?.RatePercent ?? await rules.RateAsync(due, cancellationToken).ConfigureAwait(false);
        var withheld = declaration?.TaxAmount ?? TaxVstCalculator.Cents(request.WithheldAmount ?? TaxVstCalculator.Tax(gross, rate));
        var claim = new TaxVstRefundClaim
        {
            DeclarationId = declaration?.Id,
            ClaimantName = request.ClaimantName ?? declaration?.BeneficiaryName,
            ClaimYear = request.ClaimYear ?? due.Year,
            DueDate = due,
            GrossIncome = gross,
            RatePercent = rate,
            WithheldAmount = withheld,
            RefundAmount = withheld,
            ClaimDeadline = await rules.ClaimDeadlineAsync(due, cancellationToken).ConfigureAwait(false),
            FormData = request.FormData,
            Notes = request.Notes,
        };
        await claims.AddAsync(claim, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return store.Present(claim);
    }
}
