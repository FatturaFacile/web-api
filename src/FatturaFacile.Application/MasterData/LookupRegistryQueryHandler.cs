// <copyright file="LookupRegistryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FatturaFacile.Domain.Crm;
using MediatR;

namespace FatturaFacile.Application.MasterData;

/// <summary>Handles <see cref="LookupRegistryQuery"/>.</summary>
/// <param name="registries">The registry search.</param>
public sealed partial class LookupRegistryQueryHandler(IBusinessRegistrySearch registries)
    : IRequestHandler<LookupRegistryQuery, RegistryLookupDto>
{
    private const int DefaultLimit = 10;

    [GeneratedRegex("^CHE[0-9]{9}(MWST|TVA|IVA)?$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex SwissUid { get; }

    [GeneratedRegex("^([A-Z]{2})?[0-9]{8,12}$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Vat { get; }

    [GeneratedRegex("^[A-Z]{6}[0-9]{2}[A-Z][0-9]{2}[A-Z][0-9]{3}[A-Z]$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex TaxCode { get; }

    /// <inheritdoc/>
    public Task<RegistryLookupDto> Handle(LookupRegistryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static (string Type, string Term) Classify(string raw)
    {
        var compact = Contact.NormalizeIdentifier(raw) ?? string.Empty;
        if (SwissUid.IsMatch(compact))
        {
            return ("swiss_uid", compact);
        }

        if (Vat.IsMatch(compact))
        {
            return ("vat", compact);
        }

        return TaxCode.IsMatch(compact) ? ("tax_code", compact) : ("company_name", raw.Trim());
    }

    private static string ResolveScope(string? scope, string? country, string type, string term)
    {
        if (scope is not null && !string.Equals(scope, "auto", StringComparison.Ordinal))
        {
            return scope;
        }

        if (string.Equals(type, "swiss_uid", StringComparison.Ordinal) || string.Equals(country, "CH", StringComparison.Ordinal))
        {
            return "ch";
        }

        var italian = string.Equals(country, "IT", StringComparison.Ordinal)
            || string.Equals(type, "tax_code", StringComparison.Ordinal)
            || term.StartsWith("IT", StringComparison.Ordinal);
        return italian ? "it" : "eu";
    }

    private async Task<RegistryLookupDto> HandleCoreAsync(LookupRegistryQuery request, CancellationToken cancellationToken)
    {
        var (type, term) = Classify(request.Q!);
        var country = request.Country?.ToUpperInvariant();
        var search = new RegistrySearchRequest(term, type, ResolveScope(request.Scope, country, type, term), country, request.Canton, request.Limit ?? DefaultLimit);
        var outcome = await registries.SearchAsync(search, cancellationToken).ConfigureAwait(false);
        return new RegistryLookupDto([.. outcome.Results.Take(search.Limit)], type, term, FromCache: false, outcome.Warnings);
    }
}
