// <copyright file="UpdateAreaContactCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.MemberArea;

/// <summary>
/// Handles <see cref="UpdateAreaContactCommand"/>.
/// </summary>
/// <param name="areaTokens">The area token service.</param>
/// <param name="contacts">The contact repository.</param>
/// <param name="addresses">The contact address repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateAreaContactCommandHandler(
    AssociationAreaTokenService areaTokens,
    IRepository<Contact> contacts,
    IRepository<ContactAddress> addresses,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateAreaContactCommand, UpdateAreaContactResultDto>
{
    /// <inheritdoc/>
    public Task<UpdateAreaContactResultDto> Handle(UpdateAreaContactCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<UpdateAreaContactResultDto> HandleCoreAsync(UpdateAreaContactCommand request, CancellationToken cancellationToken)
    {
        var access = await areaTokens.ResolveAccessAsync(request.AreaToken, isUnsafeMethod: true, cancellationToken).ConfigureAwait(false);
        return await AreaContactUpdater.UpdateAsync(
            access.Contact,
            new AreaContactPatch(request.Email, request.HasEmail, request.Phone, request.HasPhone, request.Address),
            contacts,
            addresses,
            unitOfWork,
            cancellationToken).ConfigureAwait(false);
    }
}
