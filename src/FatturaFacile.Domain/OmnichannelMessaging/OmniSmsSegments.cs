// <copyright file="OmniSmsSegments.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.OmnichannelMessaging;

/// <summary>Counts the SMS parts of a text (GSM 7-bit or UCS-2).</summary>
public static class OmniSmsSegments
{
    private const string Basic = "@£$¥èéùìòÇ\nØø\rÅåΔ_ΦΓΛΩΠΨΣΘΞÆæßÉ !\"#¤%&'()*+,-./0123456789:;<=>?¡ABCDEFGHIJKLMNOPQRSTUVWXYZÄÖÑÜ§¿abcdefghijklmnopqrstuvwxyzäöñüà";

    private const string Extension = "^{}\\[~]|€\f";

    /// <summary>Counts the segments.</summary>
    /// <param name="text">The text.</param>
    /// <returns>0 for an empty text.</returns>
    public static int Count(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var gsm = text.All(c => Basic.Contains(c, StringComparison.Ordinal) || Extension.Contains(c, StringComparison.Ordinal));
        var length = gsm ? text.Length + text.Count(c => Extension.Contains(c, StringComparison.Ordinal)) : text.Length;
        if (length == 0)
        {
            return 0;
        }

        var (single, part) = gsm ? (160, 153) : (70, 67);
        return length <= single ? 1 : (length + part - 1) / part;
    }
}
