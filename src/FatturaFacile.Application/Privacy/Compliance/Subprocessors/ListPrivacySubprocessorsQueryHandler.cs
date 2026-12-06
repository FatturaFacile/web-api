// <copyright file="ListPrivacySubprocessorsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Privacy.Compliance.Subprocessors;

/// <summary>
/// Handles <see cref="ListPrivacySubprocessorsQuery"/>.
/// </summary>
/// <param name="subprocessors">The subprocessor repository.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListPrivacySubprocessorsQueryHandler(IRepository<PrivacySubprocessor> subprocessors, IMapper mapper)
    : IRequestHandler<ListPrivacySubprocessorsQuery, IReadOnlyList<PrivacySubprocessorDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<PrivacySubprocessorDto>> Handle(ListPrivacySubprocessorsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<PrivacySubprocessorDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var rows = await subprocessors.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(s => s.Name, StringComparer.OrdinalIgnoreCase).ThenBy(s => s.Id).Select(mapper.Map<PrivacySubprocessorDto>)];
    }
}
