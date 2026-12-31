// <copyright file="FakePostgresServer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Buffers.Binary;
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Text;
using FatturaFacile.IntegrationTests.Networking;
using Npgsql;

namespace FatturaFacile.IntegrationTests.Observability;

/// <summary>
/// Just enough of the PostgreSQL wire protocol, on loopback, for the diagnostics adapters: trust sign-in, simple and extended
/// queries, and scripted rows or errors. The statements and the text of their parameters are recorded.
/// </summary>
public sealed class FakePostgresServer : IAsyncDisposable
{
    private const int SslRequest = 80_877_103;
    private const int GssRequest = 80_877_104;

    private readonly Func<string, PgReply?> _answer;
    private readonly string? _refusal;
    private readonly ScriptedServer _server;
    private readonly List<string> _statements = [];
    private readonly List<string> _parameters = [];

    /// <summary>Initializes a new instance of the <see cref="FakePostgresServer"/> class.</summary>
    /// <param name="answer">The reply to a statement; null for a command without rows.</param>
    /// <param name="refusal">The state of the error that refuses the sign-in, if the server refuses.</param>
    public FakePostgresServer(Func<string, PgReply?> answer, string? refusal = null)
    {
        _answer = answer;
        _refusal = refusal;
        _server = ScriptedServer.Start(IPAddress.Loopback, ServeAsync);
    }

    public IReadOnlyList<string> Statements => _statements;

    public IReadOnlyList<string> Parameters => _parameters;

    /// <summary>Gets the connection string. The type loading keyword is written by hand: its builder property is obsolete.</summary>
    public string ConnectionString => "Server Compatibility Mode=NoTypeLoading;" + new NpgsqlConnectionStringBuilder
    {
        Host = _server.Host,
        Port = _server.Port,
        Database = "fake",
        Username = "fake",
        SslMode = SslMode.Disable,
        GssEncryptionMode = GssEncryptionMode.Disable,
        Pooling = false,
        Timeout = 15,
        CommandTimeout = 15,
    }.ConnectionString;

    public ValueTask DisposeAsync() => _server.DisposeAsync();

    private static byte[] Big(int value)
    {
        var bytes = new byte[4];
        BinaryPrimitives.WriteInt32BigEndian(bytes, value);
        return bytes;
    }

    private static byte[] Small(int value)
    {
        var bytes = new byte[2];
        BinaryPrimitives.WriteInt16BigEndian(bytes, (short)value);
        return bytes;
    }

    private static byte[] Terminated(string text) => [.. Encoding.UTF8.GetBytes(text), 0];

    private static void Append(MemoryStream output, char type, params byte[][] parts)
    {
        output.WriteByte((byte)type);
        output.Write(Big(4 + parts.Sum(p => p.Length)));
        foreach (var part in parts)
        {
            output.Write(part);
        }
    }

    private static void AppendError(MemoryStream output, string severity, string sqlState) =>
        Append(output, 'E', Terminated("S" + severity), Terminated("V" + severity), Terminated("C" + sqlState), Terminated("Mscripted failure"), [0]);

    private static byte[] Encode(object value, int type, int format)
    {
        if (format == 0 || type == PgReply.TextOid)
        {
            return Encoding.UTF8.GetBytes(Convert.ToString(value, CultureInfo.InvariantCulture)!);
        }

        var bytes = new byte[type == PgReply.IntOid ? 4 : 8];
        if (type == PgReply.IntOid)
        {
            BinaryPrimitives.WriteInt32BigEndian(bytes, Convert.ToInt32(value, CultureInfo.InvariantCulture));
        }
        else if (type == PgReply.BigIntOid)
        {
            BinaryPrimitives.WriteInt64BigEndian(bytes, Convert.ToInt64(value, CultureInfo.InvariantCulture));
        }
        else
        {
            BinaryPrimitives.WriteDoubleBigEndian(bytes, Convert.ToDouble(value, CultureInfo.InvariantCulture));
        }

        return bytes;
    }

    private static int Format(IReadOnlyList<int> formats, int column) => formats.Count switch
    {
        0 => 0,
        1 => formats[0],
        _ => formats[column],
    };

    private static void AppendDescription(MemoryStream output, PgReply reply, IReadOnlyList<int> formats)
    {
        var fields = new MemoryStream();
        for (var i = 0; i < reply.Types.Count; i++)
        {
            fields.Write(Terminated("c" + i.ToString(CultureInfo.InvariantCulture)));
            fields.Write(Big(0));
            fields.Write(Small(0));
            fields.Write(Big(reply.Types[i]));
            fields.Write(Small(-1));
            fields.Write(Big(-1));
            fields.Write(Small(Format(formats, i)));
        }

        Append(output, 'T', Small(reply.Types.Count), fields.ToArray());
    }

    private static void AppendRows(MemoryStream output, PgReply reply, IReadOnlyList<int> formats)
    {
        foreach (var row in reply.Rows)
        {
            var cells = new MemoryStream();
            for (var i = 0; i < row.Length; i++)
            {
                if (row[i] is { } value)
                {
                    var bytes = Encode(value, reply.Types[i], Format(formats, i));
                    cells.Write(Big(bytes.Length));
                    cells.Write(bytes);
                }
                else
                {
                    cells.Write(Big(-1));
                }
            }

            Append(output, 'D', Small(row.Length), cells.ToArray());
        }
    }

    private static string ReadText(byte[] body, ref int offset)
    {
        var end = Array.IndexOf(body, (byte)0, offset);
        var text = Encoding.UTF8.GetString(body, offset, end - offset);
        offset = end + 1;
        return text;
    }

    private static int ReadSmall(byte[] body, ref int offset)
    {
        var value = BinaryPrimitives.ReadInt16BigEndian(body.AsSpan(offset));
        offset += 2;
        return value;
    }

    private static int ReadBig(byte[] body, ref int offset)
    {
        var value = BinaryPrimitives.ReadInt32BigEndian(body.AsSpan(offset));
        offset += 4;
        return value;
    }

    private static async Task<byte[]> ReadBodyAsync(Stream stream, CancellationToken cancellationToken)
    {
        var length = new byte[4];
        await stream.ReadExactlyAsync(length, cancellationToken);
        var body = new byte[BinaryPrimitives.ReadInt32BigEndian(length) - 4];
        await stream.ReadExactlyAsync(body, cancellationToken);
        return body;
    }

    private async Task<bool> SignInAsync(Stream stream, CancellationToken cancellationToken)
    {
        var body = await ReadBodyAsync(stream, cancellationToken);
        while (BinaryPrimitives.ReadInt32BigEndian(body) is SslRequest or GssRequest)
        {
            await stream.WriteAsync("N"u8.ToArray(), cancellationToken);
            body = await ReadBodyAsync(stream, cancellationToken);
        }

        var output = new MemoryStream();
        if (_refusal is not null)
        {
            AppendError(output, "FATAL", _refusal);
            await stream.WriteAsync(output.ToArray(), cancellationToken);
            return false;
        }

        Append(output, 'R', Big(0));
        foreach (var (name, value) in new[] { ("server_version", "16.0"), ("server_encoding", "UTF8"), ("client_encoding", "UTF8"), ("DateStyle", "ISO, MDY"), ("integer_datetimes", "on"), ("standard_conforming_strings", "on"), ("TimeZone", "UTC") })
        {
            Append(output, 'S', Terminated(name), Terminated(value));
        }

        Append(output, 'K', Big(1), Big(2));
        Append(output, 'Z', "I"u8.ToArray());
        await stream.WriteAsync(output.ToArray(), cancellationToken);
        return true;
    }

    private async Task ServeAsync(NetworkStream stream, CancellationToken cancellationToken)
    {
        if (!await SignInAsync(stream, cancellationToken))
        {
            return;
        }

        var output = new MemoryStream();
        var type = new byte[1];
        var transaction = 'I';
        PgReply? reply = null;
        List<int> formats = [];
        while (true)
        {
            await stream.ReadExactlyAsync(type, cancellationToken);
            var body = await ReadBodyAsync(stream, cancellationToken);
            var offset = 0;
            switch ((char)type[0])
            {
                case 'Q':
                    var command = ReadText(body, ref offset);
                    _statements.Add(command);
                    var verb = command.Split(' ')[0];
                    transaction = string.Equals(verb, "BEGIN", StringComparison.Ordinal) ? 'T' : 'I';
                    Append(output, 'C', Terminated(verb));
                    Append(output, 'Z', [(byte)transaction]);
                    break;
                case 'P':
                    _ = ReadText(body, ref offset);
                    var statement = ReadText(body, ref offset);
                    _statements.Add(statement);
                    reply = _answer(statement);
                    Append(output, '1');
                    break;
                case 'B':
                    formats = ReadBind(body);
                    Append(output, '2');
                    break;
                case 'D':
                    if (reply is { SqlState: null })
                    {
                        AppendDescription(output, reply, formats);
                    }
                    else
                    {
                        Append(output, 'n');
                    }

                    break;
                case 'E':
                    if (reply?.SqlState is { } state)
                    {
                        AppendError(output, "ERROR", state);
                        transaction = transaction == 'I' ? 'I' : 'E';
                    }
                    else
                    {
                        if (reply is not null)
                        {
                            AppendRows(output, reply, formats);
                        }

                        Append(output, 'C', Terminated(reply is null ? "SET" : "SELECT " + reply.Rows.Count.ToString(CultureInfo.InvariantCulture)));
                    }

                    break;
                case 'S':
                    Append(output, 'Z', [(byte)transaction]);
                    break;
                case 'X':
                    return;
                case 'H':
                    break;
                default:
                    throw new IOException("The script does not know this message.");
            }

            if ((char)type[0] is 'Q' or 'S' or 'H')
            {
                await stream.WriteAsync(output.ToArray(), cancellationToken);
                output.SetLength(0);
            }
        }
    }

    private List<int> ReadBind(byte[] body)
    {
        var offset = 0;
        _ = ReadText(body, ref offset);
        _ = ReadText(body, ref offset);

        // The formats of the parameters are not needed: the recorded parameters are texts.
        var parameterFormats = ReadSmall(body, ref offset);
        offset += parameterFormats * 2;
        var parameters = ReadSmall(body, ref offset);
        for (var i = 0; i < parameters; i++)
        {
            var length = ReadBig(body, ref offset);
            if (length >= 0)
            {
                _parameters.Add(Encoding.UTF8.GetString(body, offset, length));
                offset += length;
            }
        }

        var count = ReadSmall(body, ref offset);
        List<int> formats = [];
        for (var i = 0; i < count; i++)
        {
            formats.Add(ReadSmall(body, ref offset));
        }

        return formats;
    }
}
