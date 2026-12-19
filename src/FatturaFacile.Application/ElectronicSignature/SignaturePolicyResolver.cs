// <copyright file="SignaturePolicyResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ElectronicSignature;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>
/// Finds the policy of a document: the statutory floor of <see cref="SignaturePolicy"/> and, when the company has one that applies, its
/// template. A template can tighten the floor but never relax it, so an employment contract cannot be set to a simple signature.
/// </summary>
/// <param name="templates">The templates.</param>
public sealed class SignaturePolicyResolver(IRepository<SignatureTemplate> templates)
{
    /// <summary>Gets the stronger of two tiers.</summary>
    /// <param name="first">A tier.</param>
    /// <param name="second">Another tier.</param>
    /// <returns>The stronger one.</returns>
    public static string Stronger(string first, string? second) =>
        second is not null && SignatureLevels.Rank(second) > SignatureLevels.Rank(first) ? second : first;

    /// <summary>Finds the policy of a document: the template of the kind of document that applies from the highest amount reached.</summary>
    /// <param name="signableType">The kind of document.</param>
    /// <param name="amount">The amount of the document, if it has one.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The policy.</returns>
    public Task<SignaturePolicyResult> ResolveAsync(string signableType, decimal? amount, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(signableType);
        return ResolveCoreAsync(signableType, amount, cancellationToken);
    }

    /// <summary>Loads the template an envelope is made from.</summary>
    /// <param name="id">The template.</param>
    /// <param name="signableType">The kind of document of the envelope.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The template that can be used.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The template does not exist, is switched off or is for another kind of document.</exception>
    public Task<SignatureTemplate> RequireAsync(Guid id, string signableType, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(signableType);
        return RequireCoreAsync(id, signableType, cancellationToken);
    }

    private static void EnsureUsable(SignatureTemplate template, string signableType)
    {
        if (!template.IsActive)
        {
            throw SignatureErrors.TemplateInactive();
        }

        if (!string.Equals(template.DocumentType, signableType, StringComparison.Ordinal))
        {
            throw SignatureErrors.TemplateTypeMismatch();
        }
    }

    private async Task<SignaturePolicyResult> ResolveCoreAsync(string signableType, decimal? amount, CancellationToken cancellationToken)
    {
        var floor = SignaturePolicy.MinimumLevel(signableType, amount);
        var candidates = await templates.ListAsync(t => t.IsActive && t.DocumentType == signableType, cancellationToken).ConfigureAwait(false);
        var template = candidates
            .Where(t => t.MinAmount is null || (amount is { } value && value >= t.MinAmount))
            .OrderByDescending(t => t.MinAmount ?? decimal.MinValue)
            .ThenByDescending(t => SignatureLevels.Rank(t.RequiredLevel))
            .ThenBy(t => t.Name, StringComparer.OrdinalIgnoreCase)
            .ThenBy(t => t.Id)
            .FirstOrDefault();
        return new SignaturePolicyResult(Stronger(floor, template?.RequiredLevel), template);
    }

    private async Task<SignatureTemplate> RequireCoreAsync(Guid id, string signableType, CancellationToken cancellationToken)
    {
        var template = await templates.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw SignatureErrors.TemplateNotFound();
        EnsureUsable(template, signableType);
        return template;
    }
}
