// <copyright file="CreateRetentionPolicyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Handles <see cref="CreateRetentionPolicyCommand"/>.</summary>
/// <param name="policies">The policies.</param>
/// <param name="access">Who may do what.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateRetentionPolicyCommandHandler(IRepository<DmsRetentionPolicy> policies, DmsAccess access, IMapper mapper, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateRetentionPolicyCommand, DmsRetentionPolicyDto>
{
    /// <inheritdoc/>
    public Task<DmsRetentionPolicyDto> Handle(CreateRetentionPolicyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DmsRetentionPolicyDto> HandleCoreAsync(CreateRetentionPolicyCommand request, CancellationToken cancellationToken)
    {
        _ = await access.RequireManagerAsync(cancellationToken).ConfigureAwait(false);
        var policy = new DmsRetentionPolicy
        {
            Name = request.Name!.Trim(),
            DocumentType = string.IsNullOrWhiteSpace(request.DocumentType) ? null : request.DocumentType.Trim(),
            RetentionMonths = request.RetentionMonths!.Value,
            Action = request.Action!,
            IsActive = request.IsActive ?? true,
        };
        await policies.AddAsync(policy, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<DmsRetentionPolicyDto>(policy);
    }
}
