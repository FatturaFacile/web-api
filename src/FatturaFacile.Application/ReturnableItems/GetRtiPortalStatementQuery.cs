// <copyright file="GetRtiPortalStatementQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>The statement behind a portal link.</summary>
public sealed record GetRtiPortalStatementQuery(string Token) : IQuery<RtiStatementDto>;
