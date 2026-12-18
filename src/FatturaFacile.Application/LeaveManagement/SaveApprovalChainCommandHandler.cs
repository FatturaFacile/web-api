// <copyright file="SaveApprovalChainCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.LeaveManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>
/// Handles <see cref="SaveApprovalChainCommand"/>: a chain changes only the requests submitted afterwards, because the steps of a
/// request are a copy taken at submission.
/// </summary>
/// <param name="chains">The chains.</param>
/// <param name="steps">The steps.</param>
/// <param name="actors">The actors.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveApprovalChainCommandHandler(IRepository<LmApprovalChain> chains, IRepository<LmApprovalChainStep> steps, LmActors actors, IUnitOfWork unitOfWork)
    : IRequestHandler<SaveApprovalChainCommand, LmChainDto>
{
    /// <inheritdoc/>
    public Task<LmChainDto> Handle(SaveApprovalChainCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LmChainDto> HandleCoreAsync(SaveApprovalChainCommand request, CancellationToken cancellationToken)
    {
        await actors.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var chain = request.Id is { } id
            ? await chains.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw LmErrors.ChainNotFound()
            : null;
        var inputs = request.Steps ?? [];
        foreach (var input in inputs)
        {
            if (!await IsUsableAsync(input, cancellationToken).ConfigureAwait(false))
            {
                throw LmErrors.ChainInvalid();
            }
        }

        var active = request.IsActive ?? true;
        var leaveType = request.LeaveType!;
        var country = string.IsNullOrEmpty(request.Country) ? null : request.Country;
        if (active)
        {
            var ownId = chain?.Id;
            var clash = await chains.AnyAsync(x => x.IsActive && x.LeaveType == leaveType && x.Country == country && x.Id != ownId, cancellationToken).ConfigureAwait(false);
            if (clash)
            {
                throw LmErrors.ChainExists();
            }
        }

        var creating = chain is null;
        chain ??= new LmApprovalChain();
        chain.Name = request.Name!.Trim();
        chain.LeaveType = leaveType;
        chain.Country = country;
        chain.IsActive = active;
        if (creating)
        {
            await chains.AddAsync(chain, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            chains.Update(chain);
            var chainId = chain.Id;
            foreach (var old in await steps.ListAsync(x => x.ChainId == chainId, cancellationToken).ConfigureAwait(false))
            {
                steps.Remove(old);
            }
        }

        List<LmApprovalChainStep> saved = [];
        for (var index = 0; index < inputs.Count; index++)
        {
            var isRole = string.Equals(inputs[index].ApproverKind, LmApproverKinds.Role, StringComparison.Ordinal);
            var isUser = string.Equals(inputs[index].ApproverKind, LmApproverKinds.User, StringComparison.Ordinal);
            var step = new LmApprovalChainStep
            {
                ChainId = chain.Id,
                StepOrder = index + 1,
                Label = string.IsNullOrWhiteSpace(inputs[index].Label) ? null : inputs[index].Label!.Trim(),
                ApproverKind = inputs[index].ApproverKind!,
                ApproverRole = isRole ? inputs[index].ApproverRole : null,
                ApproverUserId = isUser ? inputs[index].ApproverUserId : null,
            };
            await steps.AddAsync(step, cancellationToken).ConfigureAwait(false);
            saved.Add(step);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return LmViews.Chain(chain, saved);
    }

    private async Task<bool> IsUsableAsync(LmChainStepInput input, CancellationToken cancellationToken) => input.ApproverKind switch
    {
        LmApproverKinds.LineManager => true,
        LmApproverKinds.Role => !string.IsNullOrEmpty(input.ApproverRole),
        LmApproverKinds.User => input.ApproverUserId is { } user && await actors.IsMemberAsync(user, cancellationToken).ConfigureAwait(false),
        _ => false,
    };
}
