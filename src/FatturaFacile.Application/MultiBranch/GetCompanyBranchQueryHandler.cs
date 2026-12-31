// <copyright file="GetCompanyBranchQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Handles <see cref="GetCompanyBranchQuery"/>.</summary>
/// <param name="records">The branches the user may work on.</param>
/// <param name="views">The branch views.</param>
public sealed class GetCompanyBranchQueryHandler(BranchRecords records, BranchViews views) : IRequestHandler<GetCompanyBranchQuery, CompanyBranchDto>
{
    /// <inheritdoc/>
    public Task<CompanyBranchDto> Handle(GetCompanyBranchQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CompanyBranchDto> HandleCoreAsync(GetCompanyBranchQuery request, CancellationToken cancellationToken)
    {
        var branch = await records.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await views.ViewAsync(branch, cancellationToken).ConfigureAwait(false);
    }
}
