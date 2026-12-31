// <copyright file="RequestAuthorizationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Associations.MemberArea;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Members;

/// <summary>Handles <see cref="RequestAuthorizationCommand"/>.</summary>
/// <remarks>The hash of the text proves what the guardian accepted.</remarks>
/// <param name="gate">The capabilities.</param>
/// <param name="members">The people.</param>
/// <param name="authorizations">The authorizations.</param>
/// <param name="protector">The field protection.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RequestAuthorizationCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationMember> members,
    IRepository<AssociationAuthorization> authorizations,
    ISecretProtector protector,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RequestAuthorizationCommand, AreaAuthorizationDto>
{
    /// <inheritdoc/>
    public Task<AreaAuthorizationDto> Handle(RequestAuthorizationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AreaAuthorizationDto> HandleCoreAsync(RequestAuthorizationCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireManageAsync(cancellationToken).ConfigureAwait(false);
        var member = await members.GetByIdAsync(request.MemberId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Member not found.");
        var authorization = new AssociationAuthorization
        {
            MinorMemberId = member.Id,
            Title = request.Title!,
            Body = request.Body!,
            BodyHash = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(request.Body!))),
            ValidUntil = request.ValidUntil,
        };
        await authorizations.AddAsync(authorization, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new AreaAuthorizationDto(
            authorization.Id, member.Id, authorization.Title, authorization.Body, authorization.Status, authorization.ValidUntil, authorization.SignedAt, protector.Reveal(authorization.SignedNameProtected), authorization.RevokedAt);
    }
}
