// <copyright file="OpenApiXmlCommentCache.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Reflection;

namespace FatturaFacile.Api.Hosting;

/// <summary>
/// Builds the XML comment cache of the OpenAPI source generator on a thread with a large stack. The generator fills the cache
/// in one method whose stack frame grows with every documented member of this assembly; first called from inside the schema
/// transformers it overflows the default stack and kills the process (document generation at build time and at runtime).
/// </summary>
internal static class OpenApiXmlCommentCache
{
    private const int StackSizeBytes = 16 * 1024 * 1024;

    /// <summary>Fills the cache; does nothing when the generator did not emit one.</summary>
    public static void Prime()
    {
        var cache = Array.Find(typeof(OpenApiXmlCommentCache).Assembly.GetTypes(), type => type.Name.EndsWith("__XmlCommentCache", StringComparison.Ordinal))
            ?.GetProperty("Cache", BindingFlags.Public | BindingFlags.Static);
        if (cache is null)
        {
            return;
        }

        var thread = new Thread(() => _ = cache.GetValue(obj: null), StackSizeBytes) { IsBackground = true };
        thread.Start();
        thread.Join();
    }
}
