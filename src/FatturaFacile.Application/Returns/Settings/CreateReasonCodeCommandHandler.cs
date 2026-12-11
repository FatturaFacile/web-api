// <copyright file="CreateReasonCodeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;
using MediatR;

namespace FatturaFacile.Application.Returns.Settings;

/// <summary>
/// Handles <see cref="CreateReasonCodeCommand"/> (Laravel "ReturnsSettingsService::createReason").
/// </summary>
/// <param name="provider">The settings provider.</param>
/// <param name="reasons">The reason codes.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateReasonCodeCommandHandler(
    ReturnsSettingsProvider provider,
    IRepository<ReturnReasonCode> reasons,
    ITenantProvider tenants,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateReasonCodeCommand, ReasonCodeDto>
{
    /// <inheritdoc/>
    public Task<ReasonCodeDto> Handle(CreateReasonCodeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ReasonCodeDto> HandleCoreAsync(CreateReasonCodeCommand command, CancellationToken cancellationToken)
    {
        _ = await provider.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var code = command.Code.Value!;
        if (await reasons.AnyAsync(r => r.Code == code, cancellationToken).ConfigureAwait(false))
        {
            throw ReturnsErrors.DuplicateReason(code);
        }

        var reason = new ReturnReasonCode(code, command.Label.Value!);
        reason.Set(command.Label.Value!, command.IsDefect.Value ?? false, command.IsActive.Value ?? true);
        reason.AssignTenant(tenants.TenantId);
        await reasons.AddAsync(reason, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ReasonCodeDto.From(reason);
    }
}
