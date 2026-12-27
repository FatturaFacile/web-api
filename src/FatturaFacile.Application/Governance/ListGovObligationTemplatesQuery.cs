// <copyright file="ListGovObligationTemplatesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Lists the templates of the compliance calendar.</summary>
public sealed record ListGovObligationTemplatesQuery : IRequest<IReadOnlyList<GovObligationTemplateDto>>;
