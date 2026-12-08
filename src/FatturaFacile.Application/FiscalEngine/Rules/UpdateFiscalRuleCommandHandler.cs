// <copyright file="UpdateFiscalRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.FiscalEngine;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FiscalEngine.Rules;

/// <summary>
/// Changes a rule of the company.
/// </summary>
/// <param name="rules">The rules.</param>
/// <param name="writer">The write rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateFiscalRuleCommandHandler(IRepository<FiscalRule> rules, FiscalRuleWriter writer, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateFiscalRuleCommand, FiscalRuleDto>
{
    /// <inheritdoc/>
    public Task<FiscalRuleDto> Handle(UpdateFiscalRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FiscalRuleDto> HandleCoreAsync(UpdateFiscalRuleCommand command, CancellationToken cancellationToken)
    {
        var rule = await writer.RequireOwnAsync(command.Id, cancellationToken).ConfigureAwait(false);
        var validFrom = command.ValidFrom.Value ?? rule.ValidFrom;
        var validTo = command.ValidTo.Or(rule.ValidTo);
        var isActive = command.IsActive.Value ?? rule.IsActive;
        if (validTo < validFrom)
        {
            throw RequestValidationException.ForField("valid_to", "The valid to field must be a date after or equal to valid from.");
        }

        if (isActive)
        {
            await writer.EnsureNoOverlapAsync(rule.Country, rule.RuleType, rule.Code, validFrom, validTo, rule.Id, cancellationToken).ConfigureAwait(false);
        }

        rule.SetValue(command.ValueDecimal.Or(rule.ValueDecimal), command.Value.HasValue ? command.Value.Value?.GetRawText() : rule.ValueJson);
        rule.SetPeriod(validFrom, validTo, isActive);
        rule.Annotate(command.LegalReference.Or(rule.LegalReference), command.Notes.Or(rule.Notes));
        rules.Update(rule);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return FiscalRuleDto.From(rule);
    }
}
