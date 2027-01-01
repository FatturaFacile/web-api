// <copyright file="ValidateIdentifierQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>Validates a fiscal or banking identifier.</summary>
/// <param name="Type">uid, iban, partita_iva, codice_fiscale or sdi_code.</param>
/// <param name="Value">The value.</param>
public sealed record ValidateIdentifierQuery(string? Type, string? Value) : IRequest<IReadOnlyDictionary<string, object?>>;
