// <copyright file="BlanketAgreementRegistrar.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.BlanketAgreements;

/// <summary>
/// Registers a new draft blanket agreement: the number is taken from the gapless series of the year of its first day, the lines
/// and the committed amount are written and the agreement is tracked for insertion. Used by the create request and by the renewal.
/// </summary>
/// <param name="agreements">The agreement repository.</param>
/// <param name="lines">The line store.</param>
/// <param name="sequence">The document number series.</param>
public sealed class BlanketAgreementRegistrar(IRepository<BlanketAgreement> agreements, BlanketAgreementLineStore lines, IDocumentSequence sequence)
{
    /// <summary>
    /// Creates a draft agreement; nothing is saved.
    /// </summary>
    /// <param name="contactId">The customer.</param>
    /// <param name="agreementType">The way the agreement is consumed.</param>
    /// <param name="validFrom">The first day of validity (its year selects the number series).</param>
    /// <param name="validTo">The last day of validity.</param>
    /// <param name="configure">Sets the remaining attributes of the agreement before its lines are written.</param>
    /// <param name="inputs">The validated lines.</param>
    /// <param name="committedAmount">The committed amount of a value based agreement, when stated.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The agreement, tracked for insertion.</returns>
    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The header, the configuration, the lines and the committed amount complete one agreement.")]
    public Task<BlanketAgreement> RegisterAsync(
        Guid contactId,
        string agreementType,
        DateOnly validFrom,
        DateOnly validTo,
        Action<BlanketAgreement> configure,
        IReadOnlyList<BlanketAgreementLineInput> inputs,
        decimal? committedAmount,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(agreementType);
        ArgumentNullException.ThrowIfNull(configure);
        ArgumentNullException.ThrowIfNull(inputs);
        return RegisterCoreAsync(contactId, agreementType, validFrom, validTo, configure, inputs, committedAmount, cancellationToken);
    }

    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The header, the configuration, the lines and the committed amount complete one agreement.")]
    private async Task<BlanketAgreement> RegisterCoreAsync(
        Guid contactId,
        string agreementType,
        DateOnly validFrom,
        DateOnly validTo,
        Action<BlanketAgreement> configure,
        IReadOnlyList<BlanketAgreementLineInput> inputs,
        decimal? committedAmount,
        CancellationToken cancellationToken)
    {
        var number = await sequence.NextAsync(DocumentTypes.BlanketAgreement, validFrom.Year, cancellationToken).ConfigureAwait(false);
        var agreement = new BlanketAgreement(contactId, number.Number, agreementType, validFrom, validTo);
        configure(agreement);
        await lines.WriteAsync(agreement, inputs, committedAmount, replace: false, cancellationToken).ConfigureAwait(false);
        await agreements.AddAsync(agreement, cancellationToken).ConfigureAwait(false);
        return agreement;
    }
}
