// <copyright file="CreateToleranceRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// Handles <see cref="CreateToleranceRuleCommand"/>.
/// </summary>
/// <param name="rules">The tolerance rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateToleranceRuleCommandHandler(IRepository<InvoiceMatchToleranceRule> rules, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateToleranceRuleCommand, InvoiceMatchToleranceRuleDto>
{
    /// <inheritdoc/>
    public Task<InvoiceMatchToleranceRuleDto> Handle(CreateToleranceRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InvoiceMatchToleranceRuleDto> HandleCoreAsync(CreateToleranceRuleCommand request, CancellationToken cancellationToken)
    {
        var rule = new InvoiceMatchToleranceRule(ToleranceRuleSettingsFactory.Build(request.Input));
        await rules.AddAsync(rule, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return InvoiceMatchPresenter.MapRule(rule);
    }
}
