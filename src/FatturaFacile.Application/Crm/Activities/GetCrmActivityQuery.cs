// <copyright file="GetCrmActivityQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Activities;

/// <summary>Reads an activity.</summary>
/// <param name="Id">The id.</param>
public sealed record GetCrmActivityQuery(Guid Id) : IQuery<CrmActivityDto>;
