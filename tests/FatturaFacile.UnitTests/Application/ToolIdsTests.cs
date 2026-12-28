// <copyright file="ToolIdsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Tools;

namespace FatturaFacile.UnitTests.Application;

/// <summary>Which tools keep drafts.</summary>
public sealed class ToolIdsTests
{
    /// <summary>Twelve of the fifteen tools keep drafts; files and campaigns are stored elsewhere or nowhere.</summary>
    [Fact]
    public void WithDocuments_LeavesOutFilesAndCampaigns()
    {
        Assert.Equal(12, ToolIds.WithDocuments.Count);
        Assert.DoesNotContain(ToolIds.CamtStatement, ToolIds.WithDocuments);
        Assert.DoesNotContain(ToolIds.PdfEditor, ToolIds.WithDocuments);
        Assert.DoesNotContain(ToolIds.MailMerge, ToolIds.WithDocuments);
    }
}
