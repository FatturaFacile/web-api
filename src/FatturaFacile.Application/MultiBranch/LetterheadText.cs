// <copyright file="LetterheadText.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>The default header and footer of a branch without its own letterhead.</summary>
public static class LetterheadText
{
    /// <summary>Gets the header: the one of the branch, else its name and address.</summary>
    /// <param name="branch">The branch.</param>
    /// <returns>The HTML.</returns>
    public static string Header(Branch branch)
    {
        ArgumentNullException.ThrowIfNull(branch);
        if (!string.IsNullOrWhiteSpace(branch.LetterheadHeaderHtml))
        {
            return branch.LetterheadHeaderHtml.Trim();
        }

        var city = string.Join(' ', new[] { branch.AddressPostalCode, branch.AddressCity }.Where(static p => !string.IsNullOrWhiteSpace(p)));
        var address = string.Join(' ', new[] { branch.AddressStreet, city }.Where(static p => !string.IsNullOrWhiteSpace(p)));
        return $"<strong>{WebUtility.HtmlEncode(branch.Name)}</strong><br>{WebUtility.HtmlEncode(address)}";
    }

    /// <summary>Gets the footer: the one of the branch, else the given registry line.</summary>
    /// <param name="branch">The branch.</param>
    /// <param name="registry">The registry line, not escaped.</param>
    /// <returns>The HTML.</returns>
    public static string Footer(Branch branch, string registry)
    {
        ArgumentNullException.ThrowIfNull(branch);
        return string.IsNullOrWhiteSpace(branch.LetterheadFooterHtml) ? WebUtility.HtmlEncode(registry) : branch.LetterheadFooterHtml.Trim();
    }
}
