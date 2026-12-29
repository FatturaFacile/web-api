// <copyright file="MultipartFormExtensions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Builds the multipart forms of the upload tests.
/// </summary>
public static class MultipartFormExtensions
{
    /// <summary>
    /// Gives a form without any part a field nobody reads: HttpClient writes such a form as a single part without headers,
    /// which the server refuses as a malformed body before it can say which file is missing.
    /// </summary>
    /// <param name="form">The form.</param>
    /// <returns>The same form.</returns>
    public static MultipartFormDataContent Readable(this MultipartFormDataContent form)
    {
        ArgumentNullException.ThrowIfNull(form);
        if (!form.Any())
        {
            form.Add(new StringContent("1"), "unused");
        }

        return form;
    }
}
