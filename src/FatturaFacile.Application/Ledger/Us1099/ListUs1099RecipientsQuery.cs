// <copyright file="ListUs1099RecipientsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Us1099;

/// <summary>
/// Lists the 1099 recipients of the tenant by name (Laravel "Us1099Controller@recipients").
/// </summary>
public sealed record ListUs1099RecipientsQuery : IQuery<IReadOnlyList<Us1099RecipientDto>>;
