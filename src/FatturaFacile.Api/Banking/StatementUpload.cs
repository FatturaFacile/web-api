// <copyright file="StatementUpload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.Banking.Statements;

namespace FatturaFacile.Api.Banking;

/// <summary>
/// Reads a statement upload: the text of the file is read up to one byte more than the limit, so that the validator can tell a
/// file that is too large without the API buffering it whole, and the "auto_reconcile" flag is taken from the form or, failing
/// that, from the query string.
/// </summary>
public static class StatementUpload
{
    /// <summary>
    /// Reads an uploaded file as UTF-8 text, without its byte order mark.
    /// </summary>
    /// <param name="file">The uploaded file.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The text.</returns>
    public static Task<string> ReadAsync(IFormFile file, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(file);
        return ReadCoreAsync(file, cancellationToken);
    }

    /// <summary>
    /// Reads the "auto_reconcile" flag as it was sent.
    /// </summary>
    /// <param name="request">The request.</param>
    /// <returns>The text of the flag, or <see langword="null"/> when it was not sent.</returns>
    public static string? ReadAutoReconcile(HttpRequest request) => ReadField(request, "auto_reconcile");

    /// <summary>
    /// Reads a field of the upload as it was sent: from the form or, failing that, from the query string.
    /// </summary>
    /// <param name="request">The request.</param>
    /// <param name="name">The name of the field.</param>
    /// <returns>The text of the field, or <see langword="null"/> when it was not sent.</returns>
    public static string? ReadField(HttpRequest request, string name)
    {
        ArgumentNullException.ThrowIfNull(request);
        var fromForm = request.HasFormContentType ? request.Form[name].ToString() : string.Empty;
        var text = fromForm.Length > 0 ? fromForm : request.Query[name].ToString();
        return text.Length > 0 ? text : null;
    }

    private static async Task<string> ReadCoreAsync(IFormFile file, CancellationToken cancellationToken)
    {
        var length = (int)Math.Min(file.Length, BankStatementUpload.MaxBytes + 1L);
        var buffer = new byte[length];
        var stream = file.OpenReadStream();
        await using (stream.ConfigureAwait(false))
        {
            await stream.ReadExactlyAsync(buffer, cancellationToken).ConfigureAwait(false);
        }

        return Encoding.UTF8.GetString(buffer).TrimStart((char)0xFEFF);
    }
}
