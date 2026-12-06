// <copyright file="ListProcurementApprovalMatricesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using MediatR;

namespace FatturaFacile.Application.Procurement.ApprovalMatrices;

/// <summary>
/// Lists the active approval matrices of purchase orders and requisitions (Laravel "ProcurementConfigurationController::matrices").
/// </summary>
/// <param name="reader">The matrix reader.</param>
public sealed class ListProcurementApprovalMatricesQueryHandler(ApprovalMatrixReader reader)
    : IRequestHandler<ListProcurementApprovalMatricesQuery, IReadOnlyList<ApprovalMatrixDto>>
{
    /// <inheritdoc />
    public Task<IReadOnlyList<ApprovalMatrixDto>> Handle(ListProcurementApprovalMatricesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private static string[] ProcurementTypes() => [.. ApprovalMatrixTargets.ProcurementAliases.Select(ApprovalMatrixTargets.StoredType)];

    private async Task<IReadOnlyList<ApprovalMatrixDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var views = await reader.ActiveAsync(ProcurementTypes(), cancellationToken).ConfigureAwait(false);
        return [.. views.Select(ApprovalMatrixPresenter.Procurement)];
    }
}
