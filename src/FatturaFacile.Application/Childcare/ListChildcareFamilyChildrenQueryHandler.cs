// <copyright file="ListChildcareFamilyChildrenQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Common;
using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Handles <see cref="ListChildcareFamilyChildrenQuery"/>.</summary>
/// <param name="family">The family behind the token.</param>
/// <param name="protector">The field protection.</param>
public sealed class ListChildcareFamilyChildrenQueryHandler(
    ChildcareFamilyAccess family,
    ISecretProtector protector)
    : IRequestHandler<ListChildcareFamilyChildrenQuery, IReadOnlyList<ChildcareFamilyChildDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ChildcareFamilyChildDto>> Handle(ListChildcareFamilyChildrenQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<ChildcareFamilyChildDto>> HandleCoreAsync(ListChildcareFamilyChildrenQuery request, CancellationToken cancellationToken)
    {
        var guardian = await family.ResolveAsync(request.Token, cancellationToken).ConfigureAwait(false);
        var found = await family.ChildrenAsync(guardian.Id, cancellationToken).ConfigureAwait(false);
        return
        [
            .. found.Select(c => new ChildcareFamilyChildDto(c.Id, c.ReferenceCode, protector.Unprotect(c.FirstNameProtected), protector.Unprotect(c.LastNameProtected))),
        ];
    }
}
