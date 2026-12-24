// <copyright file="GetCustomsDeclarationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Customs.TradeCompliance;
using FatturaFacile.Domain.Customs;
using MediatR;

namespace FatturaFacile.Application.Customs;

/// <summary>Handles <see cref="GetCustomsDeclarationQuery"/>.</summary>
/// <param name="store">The declarations.</param>
/// <param name="assessments">The assessment decisions.</param>
public sealed class GetCustomsDeclarationQueryHandler(CustomsDeclarationStore store, ICustomsAssessmentReader assessments)
    : IRequestHandler<GetCustomsDeclarationQuery, CustomsDeclarationDto>
{
    /// <inheritdoc/>
    public Task<CustomsDeclarationDto> Handle(GetCustomsDeclarationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CustomsDeclarationDto> HandleCoreAsync(GetCustomsDeclarationQuery request, CancellationToken cancellationToken)
    {
        var declaration = await store.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var lines = await store.ItemsAsync(declaration.Id, cancellationToken).ConfigureAwait(false);
        var decisions = await assessments.ListAsync(cancellationToken).ConfigureAwait(false);
        var dto = store.Present(declaration, lines);
        return decisions.Any(d => d.DeclarationId == declaration.Id)
            ? dto with { WorkflowStage = CustomsWorkflowStages.Resolve(declaration.Status, hasAssessmentDecision: true) }
            : dto;
    }
}
