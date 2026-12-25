// <copyright file="CreateTaxVstDeclarationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TaxPayments;
using MediatR;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Handles <see cref="CreateTaxVstDeclarationCommand"/>.</summary>
/// <param name="declarations">The declarations.</param>
/// <param name="rules">The fiscal rules.</param>
/// <param name="store">The records.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateTaxVstDeclarationCommandHandler(IRepository<TaxVstDeclaration> declarations, TaxVstRules rules, TaxVstStore store, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateTaxVstDeclarationCommand, TaxVstDeclarationDto>
{
    /// <inheritdoc/>
    public Task<TaxVstDeclarationDto> Handle(CreateTaxVstDeclarationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TaxVstDeclarationDto> HandleCoreAsync(CreateTaxVstDeclarationCommand request, CancellationToken cancellationToken)
    {
        var due = request.DueDate!.Value;
        var gross = TaxVstCalculator.Cents(request.GrossAmount!.Value);
        var rate = await rules.RateAsync(due, cancellationToken).ConfigureAwait(false);
        var tax = TaxVstCalculator.Tax(gross, rate);
        var declaration = new TaxVstDeclaration
        {
            FormCode = request.FormCode!,
            TaxYear = request.TaxYear ?? due.Year,
            BenefitType = string.IsNullOrEmpty(request.BenefitType) ? TaxVstBenefitTypes.Dividend : request.BenefitType,
            BeneficiaryName = request.BeneficiaryName,
            BeneficiaryCountry = request.BeneficiaryCountry?.ToUpperInvariant(),
            ResolutionDate = request.ResolutionDate,
            DueDate = due,
            GrossAmount = gross,
            RatePercent = rate,
            TaxAmount = tax,
            NetAmount = gross - tax,
            PaymentDeadline = await rules.PaymentDeadlineAsync(due, cancellationToken).ConfigureAwait(false),
            FormData = request.FormData,
            Notes = request.Notes,
        };
        await declarations.AddAsync(declaration, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return store.Present(declaration);
    }
}
