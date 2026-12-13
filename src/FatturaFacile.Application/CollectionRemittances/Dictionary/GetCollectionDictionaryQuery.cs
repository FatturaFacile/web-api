// <copyright file="GetCollectionDictionaryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CollectionRemittances.Dictionary;

/// <summary>Reads the value lists of the module.</summary>
public sealed record GetCollectionDictionaryQuery : IQuery<CollectionDictionaryDto>;
