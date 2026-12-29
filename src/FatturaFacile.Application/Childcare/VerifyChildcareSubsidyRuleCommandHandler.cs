// <copyright file="VerifyChildcareSubsidyRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Handles <see cref="VerifyChildcareSubsidyRuleCommand"/>.</summary>
/// <param name="gate">The access gate.</param>
/// <param name="rules">The rules.</param>
/// <param name="currentUser">The signed-in user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class VerifyChildcareSubsidyRuleCommandHandler(
    ChildcareAccessGate gate,
    IRepository<ChildcareSubsidyRule> rules,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<VerifyChildcareSubsidyRuleCommand, ChildcareSubsidyRuleDto>
{
    /// <inheritdoc/>
    public Task<ChildcareSubsidyRuleDto> Handle(VerifyChildcareSubsidyRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ChildcareSubsidyRuleDto> HandleCoreAsync(VerifyChildcareSubsidyRuleCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireRecordsAsync(cancellationToken).ConfigureAwait(false);
        var rule = await rules.GetByIdAsync(request.RuleId, cancellationToken).ConfigureAwait(false)
            ?? throw ChildcareErrors.NotFound();
        if (rule.VerifiedAt is not null)
        {
            throw ChildcareErrors.RuleViolation("childcare.subsidy_already_verified", "The rule is already verified.");
        }

        rule.SourceReference = request.SourceReference;
        rule.VerifiedAt = clock.UtcNow;
        rule.VerifiedBy = currentUser.UserId;
        rules.Update(rule);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ChildcareSubsidyRuleDto>(rule);
    }
}
