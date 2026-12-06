// <copyright file="DocumentSequence.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// The gapless numbering series of a document type for a tenant and a fiscal year (table "document_sequences").
/// </summary>
/// <param name="documentType">The document type (see <see cref="DocumentTypes"/>).</param>
/// <param name="fiscalYear">The fiscal year.</param>
/// <param name="prefix">The prefix of the formatted number.</param>
/// <param name="padding">The width the sequential number is padded to.</param>
public sealed class DocumentSequence(string documentType, int fiscalYear, string prefix, int padding) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The width of the sequential number when the series is created without one.
    /// </summary>
    public const int DefaultPadding = 4;

    /// <summary>
    /// The longest prefix a series can have.
    /// </summary>
    public const int PrefixMaxLength = 20;

    /// <summary>
    /// The widest padding a series can have.
    /// </summary>
    public const int MaxPadding = 10;

    /// <summary>
    /// The highest number a series can be started from.
    /// </summary>
    public const int MaxNextNumber = 999_999_999;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the document type.
    /// </summary>
    public string DocumentType { get; } = documentType;

    /// <summary>
    /// Gets the fiscal year.
    /// </summary>
    public int FiscalYear { get; } = fiscalYear;

    /// <summary>
    /// Gets the prefix of the formatted number.
    /// </summary>
    public string Prefix { get; private set; } = prefix;

    /// <summary>
    /// Gets the last sequential number handed out.
    /// </summary>
    public int LastNumber { get; private set; }

    /// <summary>
    /// Gets the width the sequential number is padded to.
    /// </summary>
    public int Padding { get; private set; } = padding;

    /// <summary>
    /// Gets a value indicating whether the series already handed out a number.
    /// </summary>
    public bool InUse => LastNumber > 0;

    /// <summary>
    /// Gets the number the series hands out next.
    /// </summary>
    public int NextNumber => LastNumber + 1;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Hands out the next sequential number.
    /// </summary>
    /// <returns>The new last number.</returns>
    public int TakeNext() => ++LastNumber;

    /// <summary>
    /// Changes the prefix and the padding.
    /// </summary>
    /// <param name="newPrefix">The prefix (1 to <see cref="PrefixMaxLength"/> characters).</param>
    /// <param name="newPadding">The padding (1 to <see cref="MaxPadding"/>).</param>
    /// <exception cref="ArgumentException">The prefix is blank or too long.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The padding is out of range.</exception>
    public void Configure(string newPrefix, int newPadding)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(newPrefix);
        if (newPrefix.Length > PrefixMaxLength)
        {
            throw new ArgumentException("The prefix is too long.", nameof(newPrefix));
        }

        ArgumentOutOfRangeException.ThrowIfLessThan(newPadding, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(newPadding, MaxPadding);
        Prefix = newPrefix;
        Padding = newPadding;
    }

    /// <summary>
    /// Sets the number the series hands out next (only meaningful while the series is not in use).
    /// </summary>
    /// <param name="nextNumber">The next number (1 to <see cref="MaxNextNumber"/>).</param>
    /// <exception cref="ArgumentOutOfRangeException">The number is out of range.</exception>
    public void StartAt(int nextNumber)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(nextNumber, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(nextNumber, MaxNextNumber);
        LastNumber = nextNumber - 1;
    }
}
