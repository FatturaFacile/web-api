// <copyright file="UpdateRetentionPolicyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Handles <see cref="UpdateRetentionPolicyCommand"/>.</summary>
/// <param name="policies">The policies.</param>
/// <param name="access">Who may do what.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateRetentionPolicyCommandHandler(IRepository<DmsRetentionPolicy> policies, DmsAccess access, IMapper mapper, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateRetentionPolicyCommand, DmsRetentionPolicyDto>
{
    /// <inheritdoc/>
    public Task<DmsRetentionPolicyDto> Handle(UpdateRetentionPolicyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DmsRetentionPolicyDto> HandleCoreAsync(UpdateRetentionPolicyCommand request, CancellationToken cancellationToken)
    {
        _ = await access.RequireManagerAsync(cancellationToken).ConfigureAwait(false);
        var policy = await policies.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw DmsRetentionErrors.NotFound();
        policy.Name = request.Name!.Trim();
        policy.DocumentType = string.IsNullOrWhiteSpace(request.DocumentType) ? null : request.DocumentType.Trim();
        policy.RetentionMonths = request.RetentionMonths!.Value;
        policy.Action = request.Action!;
        policy.IsActive = request.IsActive ?? policy.IsActive;
        policies.Update(policy);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<DmsRetentionPolicyDto>(policy);
    }
}
