// <copyright file="GetEbillHubDictionaryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PagoPaEbillHub;

/// <summary>Reads the values the screens of the eBill hub offer.</summary>
public sealed record GetEbillHubDictionaryQuery : IQuery<EbillHubDictionaryDto>;
