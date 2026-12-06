// <copyright file="RegisterPrivacyRequestCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Privacy.Compliance.Subjects;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Privacy.Compliance.Requests;

/// <summary>
/// Handles <see cref="RegisterPrivacyRequestCommand"/> (Laravel "GlobalPrivacyComplianceService::createDataSubjectRequest"):
/// the subject must belong to the tenant, the request starts as received with the deadline of the company from now.
/// </summary>
/// <param name="requests">The request repository.</param>
/// <param name="tenants">The tenant repository.</param>
/// <param name="tenantProvider">The active tenant.</param>
/// <param name="resolver">The subject resolver.</param>
/// <param name="events">The request history.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="assembler">The DTO assembler.</param>
/// <param name="clock">The clock.</param>
/// <param name="currentUser">The current user.</param>
public sealed class RegisterPrivacyRequestCommandHandler(
    IRepository<PrivacyDataSubjectRequest> requests,
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider,
    PrivacySubjectResolver resolver,
    PrivacyRequestEvents events,
    IUnitOfWork unitOfWork,
    PrivacyRequestAssembler assembler,
    IDateTimeProvider clock,
    ICurrentUserService currentUser)
    : IRequestHandler<RegisterPrivacyRequestCommand, PrivacyDataSubjectRequestDto>
{
    /// <inheritdoc/>
    public Task<PrivacyDataSubjectRequestDto> Handle(RegisterPrivacyRequestCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PrivacyDataSubjectRequestDto> HandleCoreAsync(RegisterPrivacyRequestCommand command, CancellationToken cancellationToken)
    {
        await resolver.EnsureExistsAsync(command.SubjectType!, command.SubjectId!.Value, cancellationToken).ConfigureAwait(false);
        var tenantId = tenantProvider.TenantId ?? Guid.Empty;
        var tenant = await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Tenant), tenantId);
        var days = tenant.PrivacyDeadlineDays();
        var now = clock.UtcNow;

        var created = new PrivacyDataSubjectRequest(command.RequestType!, command.SubjectType!, command.SubjectId.Value, now.AddDays(days));
        created.Register(command.Regulation, days, command.RequesterReference, command.Notes, currentUser.UserId);
        await requests.AddAsync(created, cancellationToken).ConfigureAwait(false);
        await events.RecordAsync(created, "received", fromStatus: null, PrivacyRequestStatuses.Received, currentUser.UserId, note: null, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return assembler.ToDto(created);
    }
}
