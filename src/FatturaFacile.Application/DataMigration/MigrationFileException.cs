// <copyright file="MigrationFileException.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DataMigration;

/// <summary>An uploaded file that is refused.</summary>
public sealed class MigrationFileException : Exception
{
    /// <summary>Initializes a new instance of the <see cref="MigrationFileException"/> class.</summary>
    public MigrationFileException()
        : this("unreadable_file")
    {
    }

    /// <summary>Initializes a new instance of the <see cref="MigrationFileException"/> class.</summary>
    /// <param name="code">The reason code.</param>
    public MigrationFileException(string code)
        : base(code)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="MigrationFileException"/> class.</summary>
    /// <param name="code">The reason code.</param>
    /// <param name="innerException">The cause.</param>
    public MigrationFileException(string code, Exception innerException)
        : base(code, innerException)
    {
    }
}
