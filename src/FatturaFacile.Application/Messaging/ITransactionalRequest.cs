// <copyright file="ITransactionalRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Messaging;

/// <summary>
/// Marks a request whose handler runs inside a unit-of-work transaction: the changes are saved and committed when
/// the handler succeeds and rolled back when it throws.
/// </summary>
public interface ITransactionalRequest;
