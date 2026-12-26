// <copyright file="PreviewMergeQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.MasterData;

/// <summary>Shows the partners of a merge side by side.</summary>
/// <param name="PartnerIds">Two to six partners.</param>
public sealed record PreviewMergeQuery(IReadOnlyList<Guid> PartnerIds) : IRequest<IReadOnlyList<MergePreviewPartnerDto>>;
