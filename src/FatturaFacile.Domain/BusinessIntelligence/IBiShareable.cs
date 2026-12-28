// <copyright file="IBiShareable.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.BusinessIntelligence;

/// <summary>A record with an owner that can be opened to the company or to named members (dashboards, saved queries).</summary>
public interface IBiShareable
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; }

    /// <summary>Gets the member who owns the record.</summary>
    public Guid OwnerId { get; }

    /// <summary>Gets or sets who can open the record: private, shared or company.</summary>
    public string Visibility { get; set; }
}
