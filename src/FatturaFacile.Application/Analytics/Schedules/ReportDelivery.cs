// <copyright file="ReportDelivery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics.Schedules;

/// <summary>What a transport has to deliver.</summary>
/// <param name="Channel">The transport.</param>
/// <param name="ReportName">The report.</param>
/// <param name="FileName">The file name.</param>
/// <param name="Content">The file.</param>
/// <param name="DownloadPath">The signed path of the file, relative to the API.</param>
/// <param name="Locale">The locale of the recipient texts.</param>
/// <param name="Recipients">The addresses, chats or URL of the channel.</param>
public sealed record ReportDelivery(
    string Channel,
    string ReportName,
    string FileName,
    ReadOnlyMemory<byte> Content,
    string DownloadPath,
    string? Locale,
    IReadOnlyList<string> Recipients)
{
    /// <summary>Gets the webhook signing secret.</summary>
    public string? Secret { get; init; }

    /// <summary>Gets the SFTP account.</summary>
    public ScheduleSftpSettings? Sftp { get; init; }
}
