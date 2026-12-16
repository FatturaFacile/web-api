// <copyright file="IOfficeBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DebtCollection.Offices;

/// <summary>The fields of an enforcement office.</summary>
public interface IOfficeBody
{
    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; }

    /// <summary>Gets the first postal code of the range.</summary>
    public Optional<string?> PostalCodeFrom { get; }

    /// <summary>Gets the last postal code of the range.</summary>
    public Optional<string?> PostalCodeTo { get; }

    /// <summary>Gets the street address.</summary>
    public Optional<string?> Address { get; }

    /// <summary>Gets the postal code of the office.</summary>
    public Optional<string?> PostalCode { get; }

    /// <summary>Gets the city.</summary>
    public Optional<string?> City { get; }

    /// <summary>Gets the canton.</summary>
    public Optional<string?> Canton { get; }

    /// <summary>Gets the e-mail address.</summary>
    public Optional<string?> Email { get; }
}
