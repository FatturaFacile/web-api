// <copyright file="CreatePrivacySubprocessorCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Privacy.Compliance.Subprocessors;

/// <summary>
/// Handles <see cref="CreatePrivacySubprocessorCommand"/> (Laravel "GlobalPrivacyComplianceService::storeSubprocessor").
/// </summary>
/// <param name="subprocessors">The subprocessor repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreatePrivacySubprocessorCommandHandler(IRepository<PrivacySubprocessor> subprocessors, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<CreatePrivacySubprocessorCommand, PrivacySubprocessorDto>
{
    /// <inheritdoc/>
    public Task<PrivacySubprocessorDto> Handle(CreatePrivacySubprocessorCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PrivacySubprocessorDto> HandleCoreAsync(CreatePrivacySubprocessorCommand request, CancellationToken cancellationToken)
    {
        var subprocessor = new PrivacySubprocessor(request.Name!, request.ServiceType!, request.CountryCode!);
        subprocessor.Describe(request.SafeguardMechanism, request.DpaSignedAt is { } signed ? DateOnly.FromDateTime(signed) : null, request.IsActive ?? true);
        await subprocessors.AddAsync(subprocessor, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<PrivacySubprocessorDto>(subprocessor);
    }
}
