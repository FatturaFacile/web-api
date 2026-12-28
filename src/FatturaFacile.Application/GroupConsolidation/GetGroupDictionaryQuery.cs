// <copyright file="GetGroupDictionaryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Reads the codes and companies of the screens.</summary>
public sealed record GetGroupDictionaryQuery
    : IQuery<GroupDictionaryDto>;
