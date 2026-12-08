// <copyright file="ScriptedStream.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;

namespace FatturaFacile.IntegrationTests.Sdi;

/// <summary>
/// A server that answers with prepared lines and records what it is sent.
/// </summary>
/// <param name="lines">The answers.</param>
public sealed class ScriptedStream(params string[] lines) : Stream
{
    private readonly MemoryStream _answers = new(Encoding.UTF8.GetBytes(string.Concat(lines.Select(l => l + "\r\n"))));
    private readonly StringBuilder _sent = new();

    public string Sent => _sent.ToString();

    public override bool CanRead => true;

    public override bool CanSeek => false;

    public override bool CanWrite => true;

    public override long Length => _answers.Length;

    public override long Position
    {
        get => _answers.Position;
        set => throw new NotSupportedException();
    }

    public override int Read(byte[] buffer, int offset, int count) => _answers.Read(buffer, offset, count);

    public override void Write(byte[] buffer, int offset, int count) => _sent.Append(Encoding.UTF8.GetString(buffer, offset, count));

    public override void Flush()
    {
        // Nothing is buffered.
    }

    public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();

    public override void SetLength(long value) => throw new NotSupportedException();

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _answers.Dispose();
        }

        base.Dispose(disposing);
    }
}
