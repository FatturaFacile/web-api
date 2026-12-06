// <copyright file="ListPasskeysQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Passkeys;

/// <summary>
/// Lists the active passkeys of the signed-in user.
/// </summary>
public sealed record ListPasskeysQuery : IQuery<IReadOnlyList<PasskeyDto>>;
