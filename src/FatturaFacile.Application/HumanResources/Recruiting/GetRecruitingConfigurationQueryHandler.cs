// <copyright file="GetRecruitingConfigurationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Handles <see cref="GetRecruitingConfigurationQuery"/>.</summary>
/// <param name="reader">Reads the configuration.</param>
public sealed class GetRecruitingConfigurationQueryHandler(RecruitingConfigurationReader reader) : IRequestHandler<GetRecruitingConfigurationQuery, RecruitingConfigurationDto>
{
    /// <inheritdoc/>
    public Task<RecruitingConfigurationDto> Handle(GetRecruitingConfigurationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<RecruitingConfigurationDto> HandleCoreAsync(CancellationToken cancellationToken) =>
        await reader.ViewAsync(await reader.RowAsync(cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
}
