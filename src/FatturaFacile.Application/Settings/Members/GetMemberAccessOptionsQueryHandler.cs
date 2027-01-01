// <copyright file="GetMemberAccessOptionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Platform.Admin;
using MediatR;

namespace FatturaFacile.Application.Settings.Members;

/// <summary>
/// Handles <see cref="GetMemberAccessOptionsQuery"/>.
/// </summary>
/// <param name="administration">The shared membership rules.</param>
public sealed class GetMemberAccessOptionsQueryHandler(MemberAdministration administration) : IRequestHandler<GetMemberAccessOptionsQuery, MemberAccessOptionsDto>
{
    /// <inheritdoc />
    public async Task<MemberAccessOptionsDto> Handle(GetMemberAccessOptionsQuery request, CancellationToken cancellationToken) =>
        new(AdminAccessCatalog.Roles, await administration.ModulesAsync(cancellationToken).ConfigureAwait(false), AdminAccessCatalog.Levels);
}
