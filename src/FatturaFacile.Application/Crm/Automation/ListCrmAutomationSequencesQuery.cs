// <copyright file="ListCrmAutomationSequencesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Automation;

/// <summary>Lists the sequences by name with their steps, or reads one.</summary>
/// <param name="Id">The sequence to read.</param>
public sealed record ListCrmAutomationSequencesQuery(Guid? Id = null) : IQuery<IReadOnlyList<CrmAutomationSequenceDto>>;
