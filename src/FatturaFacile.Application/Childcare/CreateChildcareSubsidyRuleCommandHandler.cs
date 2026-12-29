// <copyright file="CreateChildcareSubsidyRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Handles <see cref="CreateChildcareSubsidyRuleCommand"/>.</summary>
/// <param name="gate">The access gate.</param>
/// <param name="rules">The rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateChildcareSubsidyRuleCommandHandler(
    ChildcareAccessGate gate,
    IRepository<ChildcareSubsidyRule> rules,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<CreateChildcareSubsidyRuleCommand, ChildcareSubsidyRuleDto>
{
    /// <inheritdoc/>
    public Task<ChildcareSubsidyRuleDto> Handle(CreateChildcareSubsidyRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ChildcareSubsidyRuleDto> HandleCoreAsync(CreateChildcareSubsidyRuleCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireRecordsAsync(cancellationToken).ConfigureAwait(false);
        var parameters = request.Parameters!.Value;
        ChildcareSubsidyCalculator.AssertValidParameters(request.Method!, parameters);
        var rule = new ChildcareSubsidyRule
        {
            Canton = request.Canton!,
            Name = request.Name!.Trim(),
            Method = request.Method!,
            ParametersJson = parameters.GetRawText(),
            ValidFrom = request.ValidFrom!.Value,
            ValidTo = request.ValidTo,
            SourceReference = request.SourceReference,
        };
        await rules.AddAsync(rule, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ChildcareSubsidyRuleDto>(rule);
    }
}
