// <copyright file="GetToolSenderQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Tools.Documents;

/// <summary>Gets the company of the request as the sender of a new document.</summary>
public sealed record GetToolSenderQuery : IRequest<ToolSenderDto>;
