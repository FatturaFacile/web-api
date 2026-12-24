// <copyright file="PrintSvgText.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Xml.Linq;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>
/// Places the characters of a text element and its tspans: x, y, dx and dy (their first value) and text-anchor are honoured; white space collapses.
/// Rotation, text paths, letter spacing and writing modes are not.
/// </summary>
internal static class PrintSvgText
{
    private const int MaxCharacters = 2000;
    private const int MaxDepth = 8;

    /// <summary>Lays out a text element.</summary>
    /// <param name="text">The text element.</param>
    /// <param name="style">The style of the text element.</param>
    /// <param name="sheet">The style sheet.</param>
    /// <returns>The visible runs.</returns>
    public static List<PrintSvgTextRun> Layout(XElement text, PrintSvgStyle style, PrintSvgStyleSheet sheet)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(style);
        ArgumentNullException.ThrowIfNull(sheet);
        var state = new State(sheet);
        Visit(text, style, state, 0);
        state.Flush();
        return state.Runs;
    }

    private static double? First(XElement element, string name) =>
        PrintSvgPath.Numbers(element.Attribute(name)?.Value ?? string.Empty) is [var value, ..] ? value : null;

    private static bool IsSpan(string name) => string.Equals(name, "tspan", StringComparison.Ordinal) || string.Equals(name, "a", StringComparison.Ordinal);

    private static void Visit(XElement element, PrintSvgStyle style, State state, int depth)
    {
        var (x, y) = (First(element, "x"), First(element, "y"));
        if (x is not null || y is not null)
        {
            // An absolute position starts a new chunk, which is aligned on its own.
            state.Flush();
            state.X = x ?? state.X;
            state.Y = y ?? state.Y;
            state.Anchor = style.Anchor;
        }

        state.X += First(element, "dx") ?? 0d;
        state.Y += First(element, "dy") ?? 0d;
        foreach (var node in element.Nodes())
        {
            if (node is XText characters)
            {
                state.Add(element, style, characters.Value);
            }
            else if (node is XElement child && depth < MaxDepth && IsSpan(child.Name.LocalName))
            {
                var childStyle = style.Apply(child, state.Sheet);
                if (!childStyle.Hidden)
                {
                    Visit(child, childStyle, state, depth + 1);
                }
            }
        }
    }

    private sealed class State(PrintSvgStyleSheet sheet)
    {
        private readonly List<PrintSvgTextRun> _chunk = [];
        private double _start;
        private int _characters;
        private bool _space = true;

        public PrintSvgStyleSheet Sheet { get; } = sheet;

        public List<PrintSvgTextRun> Runs { get; } = [];

        public double X { get; set; }

        public double Y { get; set; }

        public string Anchor { get; set; } = "start";

        public void Add(XElement element, PrintSvgStyle style, string value)
        {
            var text = new System.Text.StringBuilder();
            foreach (var character in value)
            {
                var white = char.IsWhiteSpace(character);
                if ((!white || !_space) && _characters < MaxCharacters)
                {
                    _ = text.Append(white ? ' ' : character);
                    _characters++;
                }

                _space = white;
            }

            if (text.Length == 0)
            {
                return;
            }

            if (_chunk.Count == 0)
            {
                _start = X;
                Anchor = style.Anchor;
            }

            var (lines, width) = PrintSvgStrokeFont.Layout(text.ToString(), X, Y, style.FontSize);
            _chunk.Add(new PrintSvgTextRun(element, style, lines));
            X += width;
        }

        public void Flush()
        {
            var width = X - _start;
            var shift = Anchor switch
            {
                "middle" => -width / 2d,
                "end" => -width,
                _ => 0d,
            };
            Runs.AddRange(_chunk.Select(run => run with { Lines = run.Lines.ConvertAll(line => line.ConvertAll(point => (point.X + shift, point.Y))) }));
            _chunk.Clear();
        }
    }
}
