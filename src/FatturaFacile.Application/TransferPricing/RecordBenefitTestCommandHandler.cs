// <copyright file="RecordBenefitTestCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TransferPricing;
using MediatR;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Handles <see cref="RecordBenefitTestCommand"/>: the test is verified only when every point is ticked.</summary>
/// <param name="agreements">The agreements.</param>
/// <param name="views">The agreement views.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RecordBenefitTestCommandHandler(IRepository<TransferPricingAgreement> agreements, AgreementViews views, IUnitOfWork unitOfWork)
    : IRequestHandler<RecordBenefitTestCommand, AgreementDto>
{
    /// <inheritdoc/>
    public Task<AgreementDto> Handle(RecordBenefitTestCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AgreementDto> HandleCoreAsync(RecordBenefitTestCommand request, CancellationToken cancellationToken)
    {
        var agreement = await views.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        BenefitCheck[] checklist =
        [
            .. TransferPricingVocabulary.BenefitChecklist.Select(key =>
            {
                var sent = request.Checklist?.FirstOrDefault(i => string.Equals(i.Key, key, StringComparison.Ordinal));
                return new BenefitCheck(key, sent?.Checked ?? false, sent?.EvidenceNote);
            }),
        ];

        agreement.BenefitTestChecklist = checklist;
        agreement.BenefitTestDescription = request.Description ?? agreement.BenefitTestDescription;
        agreement.BenefitTestVerified = request.Verified == true && Array.TrueForAll(checklist, i => i.Checked);
        agreements.Update(agreement);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await views.ViewAsync(agreement, cancellationToken).ConfigureAwait(false);
    }
}
