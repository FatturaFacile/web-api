// <copyright file="UpdateToleranceRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// Handles <see cref="UpdateToleranceRuleCommand"/>.
/// </summary>
/// <param name="rules">The tolerance rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateToleranceRuleCommandHandler(IRepository<InvoiceMatchToleranceRule> rules, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateToleranceRuleCommand, InvoiceMatchToleranceRuleDto>
{
    /// <inheritdoc/>
    public Task<InvoiceMatchToleranceRuleDto> Handle(UpdateToleranceRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InvoiceMatchToleranceRuleDto> HandleCoreAsync(UpdateToleranceRuleCommand request, CancellationToken cancellationToken)
    {
        var rule = await rules.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(InvoiceMatchToleranceRule), request.Id);
        rule.Apply(ToleranceRuleSettingsFactory.Build(request.Input));
        rules.Update(rule);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return InvoiceMatchPresenter.MapRule(rule);
    }
}
