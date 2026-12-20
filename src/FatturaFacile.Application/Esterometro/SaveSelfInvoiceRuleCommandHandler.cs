// <copyright file="SaveSelfInvoiceRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Esterometro;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Esterometro;

/// <summary>
/// Handles <see cref="SaveSelfInvoiceRuleCommand"/>. The global rules are read-only: for the caller they do not exist when it
/// comes to changing or deleting them.
/// </summary>
/// <param name="rules">The rules.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveSelfInvoiceRuleCommandHandler(IRepository<SelfInvoiceClassificationRule> rules, IMapper mapper, IUnitOfWork unitOfWork)
    : IRequestHandler<SaveSelfInvoiceRuleCommand, SelfInvoiceRuleDto>
{
    private const int DefaultPriority = 50;

    /// <inheritdoc/>
    public Task<SelfInvoiceRuleDto> Handle(SaveSelfInvoiceRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Apply(SelfInvoiceClassificationRule rule, SaveSelfInvoiceRuleCommand request)
    {
        rule.Code = request.Code!;
        rule.Name = request.Name!;
        rule.DocumentType = request.DocumentType!;
        rule.SupplierRegion = request.SupplierRegion!;
        rule.TransactionNature = request.TransactionNature!;
        rule.DefaultVatRate = request.DefaultVatRate!.Value;
        rule.DefaultDeductibilityPercent = request.DefaultDeductibilityPercent!.Value;
        rule.SupplierCountryCode = request.SupplierCountryCode.Or(rule.SupplierCountryCode);
        rule.SourceVatNaturePrefix = request.SourceVatNaturePrefix.Or(rule.SourceVatNaturePrefix);
        rule.DefaultVatNature = request.DefaultVatNature.Or(rule.DefaultVatNature);
        rule.LegalReference = request.LegalReference.Or(rule.LegalReference);
        rule.SoggettoEmittente = request.SoggettoEmittente.Value ?? rule.SoggettoEmittente;
        rule.Priority = request.Priority.Value ?? rule.Priority;
        rule.IsActive = request.IsActive.Value ?? rule.IsActive;
    }

    private async Task<SelfInvoiceRuleDto> HandleCoreAsync(SaveSelfInvoiceRuleCommand request, CancellationToken cancellationToken)
    {
        SelfInvoiceClassificationRule rule;
        if (request.Id is { } id)
        {
            rule = await rules.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) is { TenantId: not null } found
                ? found
                : throw EsterometroErrors.RuleNotFound();
            Apply(rule, request);
            rules.Update(rule);
        }
        else
        {
            rule = new SelfInvoiceClassificationRule { SoggettoEmittente = SelfInvoiceDocumentTypes.BuyerIssuer, Priority = DefaultPriority };
            Apply(rule, request);
            await rules.AddAsync(rule, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<SelfInvoiceRuleDto>(rule);
    }
}
