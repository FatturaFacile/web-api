// <copyright file="GetOmniTemplateQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>One template.</summary>
/// <param name="Id">The template.</param>
public sealed record GetOmniTemplateQuery(Guid Id) : IRequest<OmniTemplateDto>;
