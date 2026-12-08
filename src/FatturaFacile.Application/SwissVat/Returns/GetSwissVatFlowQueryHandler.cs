// <copyright file="GetSwissVatFlowQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissVat.Setup;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SwissVat;
using MediatR;

namespace FatturaFacile.Application.SwissVat.Returns;

/// <summary>
/// Handles <see cref="GetSwissVatFlowQuery"/>.
/// </summary>
/// <param name="returns">The return repository.</param>
/// <param name="exports">The export repository.</param>
public sealed class GetSwissVatFlowQueryHandler(
    IRepository<SwissVatReturn> returns,
    IRepository<SwissVatXmlExport> exports) : IRequestHandler<GetSwissVatFlowQuery, SwissVatFlowDto>
{
    /// <inheritdoc/>
    public Task<SwissVatFlowDto> Handle(GetSwissVatFlowQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SwissVatFlowDto> HandleCoreAsync(GetSwissVatFlowQuery query, CancellationToken cancellationToken)
    {
        var swissReturn = await returns.GetByIdAsync(query.Id, cancellationToken).ConfigureAwait(false) ?? throw SwissVatRefusals.ReturnMissing();
        var history = await exports.ListAsync(e => e.SwissVatReturnId == query.Id, cancellationToken).ConfigureAwait(false);
        return SwissVatFlowBuilder.Build(swissReturn, history);
    }
}
