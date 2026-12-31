// <copyright file="GetTemplateQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Shows a template.</summary>
/// <param name="Id">The identifier.</param>
public sealed record GetTemplateQuery(Guid Id) : IRequest<CommunicationTemplateDto>;
