// <copyright file="SaveCustomFieldLayoutCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.CustomFields;

/// <summary>Saves the form layout of an entity.</summary>
/// <param name="Entity">The entity of the route.</param>
/// <param name="Tabs">The tabs, or <see langword="null"/> when absent.</param>
public sealed record SaveCustomFieldLayoutCommand(string Entity, IReadOnlyList<CustomFieldLayoutTabInput>? Tabs) : IRequest<CustomFieldLayoutViewDto>, ITransactionalRequest;
