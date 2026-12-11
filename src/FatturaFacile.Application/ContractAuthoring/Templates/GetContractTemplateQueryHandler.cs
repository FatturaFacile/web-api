// <copyright file="GetContractTemplateQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.Common;
using MediatR;

namespace FatturaFacile.Application.ContractAuthoring.Templates;

/// <summary>
/// Handles <see cref="GetContractTemplateQuery"/>.
/// </summary>
/// <param name="book">The template book.</param>
public sealed class GetContractTemplateQueryHandler(ContractTemplateBook book) : IRequestHandler<GetContractTemplateQuery, ContractTemplateDto>
{
    /// <inheritdoc/>
    public Task<ContractTemplateDto> Handle(GetContractTemplateQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ContractTemplateDto> HandleCoreAsync(GetContractTemplateQuery query, CancellationToken cancellationToken)
    {
        var template = await book.RequireAsync(query.Id, cancellationToken).ConfigureAwait(false);
        return (await book.PresentAsync([template], cancellationToken).ConfigureAwait(false))[0];
    }
}
