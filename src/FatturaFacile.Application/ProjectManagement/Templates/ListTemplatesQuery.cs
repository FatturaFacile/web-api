// <copyright file="ListTemplatesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Templates;

/// <summary>Lists the active templates.</summary>
public sealed record ListTemplatesQuery : IRequest<IReadOnlyList<ProjectTemplateDto>>;
