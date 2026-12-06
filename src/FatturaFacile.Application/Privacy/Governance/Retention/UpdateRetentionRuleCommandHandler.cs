// <copyright file="UpdateRetentionRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Privacy.Governance.Retention;

/// <summary>
/// Handles <see cref="UpdateRetentionRuleCommand"/>: a statutory locked rule refuses a period or action (422, even when the
/// value is the current one, as in Laravel).
/// </summary>
/// <param name="rules">The rule repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateRetentionRuleCommandHandler(IRepository<DataRetentionRule> rules, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<UpdateRetentionRuleCommand, DataRetentionRuleDto>
{
    /// <inheritdoc/>
    public Task<DataRetentionRuleDto> Handle(UpdateRetentionRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DataRetentionRuleDto> HandleCoreAsync(UpdateRetentionRuleCommand command, CancellationToken cancellationToken)
    {
        var rule = await rules.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(DataRetentionRule), command.Id);
        if (rule.IsStatutoryLocked && (command.RetentionDays.HasValue || command.ActionOnExpiry.HasValue))
        {
            throw new BusinessRuleViolationException("retention_rule_locked", "The retention of a statutory locked module is fixed by law and cannot be changed.");
        }

        if (command.RetentionDays.Value is { } days)
        {
            rule.ChangeRetentionDays(days);
        }

        if (command.ActionOnExpiry.Value is { } action)
        {
            rule.ChangeAction(action);
        }

        if (command.IsEnabled.Value is { } enabled)
        {
            rule.SetEnabled(enabled);
        }

        if (command.LegalBasisNote.HasValue)
        {
            rule.SetLegalBasisNote(command.LegalBasisNote.Value);
        }

        rules.Update(rule);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<DataRetentionRuleDto>(rule);
    }
}
