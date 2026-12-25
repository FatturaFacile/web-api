// <copyright file="SaveCompanyMemberCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>Handles <see cref="SaveCompanyMemberCommand"/>: reserved to the owner and the administrators.</summary>
/// <param name="access">The access rules.</param>
/// <param name="members">The company memberships.</param>
/// <param name="memberships">The tenant memberships.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SaveCompanyMemberCommandHandler(CorporateAccess access, IRepository<CompanyMember> members, IRepository<TenantMembership> memberships, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<SaveCompanyMemberCommand, CompanyMemberDto>
{
    /// <inheritdoc/>
    public Task<CompanyMemberDto> Handle(SaveCompanyMemberCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CompanyMemberDto> HandleCoreAsync(SaveCompanyMemberCommand request, CancellationToken cancellationToken)
    {
        var company = await access.RequireAdministeredCompanyAsync(request.CompanyId, cancellationToken).ConfigureAwait(false);
        var userId = request.UserId!.Value;
        var tenantId = company.TenantId!.Value;
        if (!await memberships.AnyAsync(m => m.TenantId == tenantId && m.UserId == userId, cancellationToken).ConfigureAwait(false))
        {
            throw RequestValidationException.ForField("user_id", "The selected user id is invalid.");
        }

        var rows = await members.ListAsync(m => m.CompanyId == company.Id && m.UserId == userId, cancellationToken).ConfigureAwait(false);
        var member = rows.Count > 0 ? rows[0] : new CompanyMember { CompanyId = company.Id, UserId = userId };
        member.Role = request.Role!;
        member.Permissions = [.. (request.Permissions ?? []).Distinct(StringComparer.Ordinal)];
        if (rows.Count > 0)
        {
            members.Update(member);
        }
        else
        {
            await members.AddAsync(member, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<CompanyMemberDto>(member);
    }
}
