// <copyright file="PrintSvgPath.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Reads the data of an SVG path (M L H V C S Q T A Z, absolute and relative) and flattens the curves to polylines.</summary>
internal static partial class PrintSvgPath
{
    private const int MaxPoints = 400_000;
    private const int MaxSegments = 160;
    private const double Epsilon = 1e-9;

    [GeneratedRegex(@"[MmLlHhVvCcSsQqTtAaZz]|[-+]?(?:\d+\.?\d*|\.\d+)(?:[eE][-+]?\d+)?", RegexOptions.None, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Tokens { get; }

    /// <summary>Reads every number of a text.</summary>
    /// <param name="text">The text, numbers separated by anything that is not part of a number.</param>
    /// <returns>The numbers.</returns>
    public static List<double> Numbers(string text)
    {
        var numbers = new List<double>();
        foreach (Match match in Tokens.Matches(text))
        {
            if (double.TryParse(match.Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var number))
            {
                numbers.Add(number);
            }
        }

        return numbers;
    }

    /// <summary>Reads a path.</summary>
    /// <param name="data">The value of the d attribute.</param>
    /// <param name="scale">The device pixels of one user unit, to choose how finely a curve is flattened.</param>
    /// <returns>The sub-paths in user units.</returns>
    public static List<PrintSvgSubpath> Parse(string data, double scale)
    {
        var reader = new Reader(data, Math.Max(scale, 0.01d));
        reader.Run();
        return reader.Result;
    }

    [StructLayout(LayoutKind.Auto)]
    private record struct Cursor(double X, double Y, double StartX, double StartY, double ControlX, double ControlY, char Previous);

    private sealed class Reader(string data, double scale)
    {
        private readonly List<string> _tokens = [.. Tokens.Matches(data).Select(match => match.Value)];
        private int _index;
        private Cursor _cursor;
        private List<(double X, double Y)>? _current;
        private int _points;

        public List<PrintSvgSubpath> Result { get; } = [];

        public void Run()
        {
            var command = '\0';
            while (_index < _tokens.Count && _points < MaxPoints)
            {
                if (char.IsLetter(_tokens[_index][0]))
                {
                    command = _tokens[_index++][0];
                    if (command is 'Z' or 'z')
                    {
                        Close();
                        continue;
                    }
                }

                if (command is '\0' or 'Z' or 'z' || !Execute(command))
                {
                    break;
                }

                command = command switch
                {
                    'M' => 'L',
                    'm' => 'l',
                    _ => command,
                };
            }

            Finish();
        }

        private static bool Absolute(char command) => char.IsUpper(command);

        private bool Take(int count, out double[] values)
        {
            values = new double[count];
            for (var index = 0; index < count; index++)
            {
                if (_index >= _tokens.Count || char.IsLetter(_tokens[_index][0]) || !double.TryParse(_tokens[_index], NumberStyles.Float, CultureInfo.InvariantCulture, out values[index]))
                {
                    return false;
                }

                _index++;
            }

            return true;
        }

        private bool Execute(char command)
        {
            var absolute = Absolute(command);
            return char.ToUpperInvariant(command) switch
            {
                'M' => Take(2, out var move) && MoveTo(absolute ? move[0] : _cursor.X + move[0], absolute ? move[1] : _cursor.Y + move[1]),
                'L' => Take(2, out var line) && LineTo(absolute ? line[0] : _cursor.X + line[0], absolute ? line[1] : _cursor.Y + line[1]),
                'H' => Take(1, out var horizontal) && LineTo(absolute ? horizontal[0] : _cursor.X + horizontal[0], _cursor.Y),
                'V' => Take(1, out var vertical) && LineTo(_cursor.X, absolute ? vertical[0] : _cursor.Y + vertical[0]),
                'C' => Take(6, out var cubic) && Cubic(command, cubic),
                'S' => Take(4, out var smooth) && Smooth(command, smooth),
                'Q' => Take(4, out var quadratic) && Quadratic(command, quadratic),
                'T' => Take(2, out var shorthand) && Shorthand(command, shorthand),
                'A' => Take(7, out var arc) && Arc(command, arc),
                _ => false,
            };
        }

        private bool MoveTo(double x, double y)
        {
            Finish();
            _current = [(x, y)];
            _points++;
            _cursor = new Cursor(x, y, x, y, x, y, 'M');
            return true;
        }

        private bool LineTo(double x, double y)
        {
            Ensure();
            _current!.Add((x, y));
            _points++;
            _cursor = _cursor with { X = x, Y = y, ControlX = x, ControlY = y, Previous = 'L' };
            return true;
        }

        private void Ensure()
        {
            if (_current is null)
            {
                _current = [(_cursor.StartX, _cursor.StartY)];
                _points++;
            }
        }

        private void Close()
        {
            if (_current is not null)
            {
                Result.Add(new PrintSvgSubpath(_current, Closed: true));
                _current = null;
            }

            _cursor = _cursor with { X = _cursor.StartX, Y = _cursor.StartY, Previous = 'Z' };
        }

        private void Finish()
        {
            if (_current is { Count: > 1 })
            {
                Result.Add(new PrintSvgSubpath(_current, Closed: false));
            }

            _current = null;
        }

        private bool Cubic(char command, double[] v)
        {
            var (ox, oy) = Absolute(command) ? (0d, 0d) : (_cursor.X, _cursor.Y);
            AddCubic(_cursor.X, _cursor.Y, [v[0] + ox, v[1] + oy, v[2] + ox, v[3] + oy], v[4] + ox, v[5] + oy);
            _cursor = _cursor with { ControlX = v[2] + ox, ControlY = v[3] + oy, Previous = 'C' };
            return true;
        }

        private bool Smooth(char command, double[] v)
        {
            var (ox, oy) = Absolute(command) ? (0d, 0d) : (_cursor.X, _cursor.Y);
            var (c1x, c1y) = _cursor.Previous is 'C' ? ((2 * _cursor.X) - _cursor.ControlX, (2 * _cursor.Y) - _cursor.ControlY) : (_cursor.X, _cursor.Y);
            AddCubic(_cursor.X, _cursor.Y, [c1x, c1y, v[0] + ox, v[1] + oy], v[2] + ox, v[3] + oy);
            _cursor = _cursor with { ControlX = v[0] + ox, ControlY = v[1] + oy, Previous = 'C' };
            return true;
        }

        private bool Quadratic(char command, double[] v)
        {
            var (ox, oy) = Absolute(command) ? (0d, 0d) : (_cursor.X, _cursor.Y);
            AddQuadratic(v[0] + ox, v[1] + oy, v[2] + ox, v[3] + oy);
            return true;
        }

        private bool Shorthand(char command, double[] v)
        {
            var (ox, oy) = Absolute(command) ? (0d, 0d) : (_cursor.X, _cursor.Y);
            var (cx, cy) = _cursor.Previous is 'Q' ? ((2 * _cursor.X) - _cursor.ControlX, (2 * _cursor.Y) - _cursor.ControlY) : (_cursor.X, _cursor.Y);
            AddQuadratic(cx, cy, v[0] + ox, v[1] + oy);
            return true;
        }

        private void AddQuadratic(double cx, double cy, double x, double y)
        {
            var (x0, y0) = (_cursor.X, _cursor.Y);
            AddCubic(x0, y0, [x0 + (2d / 3d * (cx - x0)), y0 + (2d / 3d * (cy - y0)), x + (2d / 3d * (cx - x)), y + (2d / 3d * (cy - y))], x, y);
            _cursor = _cursor with { ControlX = cx, ControlY = cy, Previous = 'Q' };
        }

        private void AddCubic(double x0, double y0, double[] control, double x3, double y3)
        {
            var (x1, y1, x2, y2) = (control[0], control[1], control[2], control[3]);
            Ensure();
            var length = Math.Sqrt(((x1 - x0) * (x1 - x0)) + ((y1 - y0) * (y1 - y0)))
                + Math.Sqrt(((x2 - x1) * (x2 - x1)) + ((y2 - y1) * (y2 - y1)))
                + Math.Sqrt(((x3 - x2) * (x3 - x2)) + ((y3 - y2) * (y3 - y2)));
            var steps = Math.Clamp((int)Math.Ceiling(length * scale / 3d), 6, MaxSegments);
            for (var step = 1; step <= steps; step++)
            {
                var t = step / (double)steps;
                var u = 1d - t;
                var x = (u * u * u * x0) + (3d * u * u * t * x1) + (3d * u * t * t * x2) + (t * t * t * x3);
                var y = (u * u * u * y0) + (3d * u * u * t * y1) + (3d * u * t * t * y2) + (t * t * t * y3);
                _current!.Add((x, y));
            }

            _points += steps;
            _cursor = _cursor with { X = x3, Y = y3 };
        }

        private bool Arc(char command, double[] v)
        {
            var (ox, oy) = Absolute(command) ? (0d, 0d) : (_cursor.X, _cursor.Y);
            var (x0, y0, x, y) = (_cursor.X, _cursor.Y, v[5] + ox, v[6] + oy);
            Ensure();
            var (rx, ry) = (Math.Abs(v[0]), Math.Abs(v[1]));
            if (rx < Epsilon || ry < Epsilon || (Math.Abs(x0 - x) < Epsilon && Math.Abs(y0 - y) < Epsilon))
            {
                return LineTo(x, y);
            }

            var phi = v[2] * Math.PI / 180d;
            var (cosPhi, sinPhi) = (Math.Cos(phi), Math.Sin(phi));
            var (dx, dy) = ((x0 - x) / 2d, (y0 - y) / 2d);
            var (x1, y1) = ((cosPhi * dx) + (sinPhi * dy), (-sinPhi * dx) + (cosPhi * dy));
            var lambda = (x1 * x1 / (rx * rx)) + (y1 * y1 / (ry * ry));
            if (lambda > 1d)
            {
                rx *= Math.Sqrt(lambda);
                ry *= Math.Sqrt(lambda);
            }

            var numerator = (rx * rx * ry * ry) - (rx * rx * y1 * y1) - (ry * ry * x1 * x1);
            var denominator = (rx * rx * y1 * y1) + (ry * ry * x1 * x1);
            var factor = Math.Sqrt(Math.Max(0d, numerator / denominator)) * ((v[3] >= Epsilon) == (v[4] >= Epsilon) ? -1d : 1d);
            var (cxp, cyp) = (factor * rx * y1 / ry, -factor * ry * x1 / rx);
            var (cx, cy) = ((cosPhi * cxp) - (sinPhi * cyp) + ((x0 + x) / 2d), (sinPhi * cxp) + (cosPhi * cyp) + ((y0 + y) / 2d));
            var start = Math.Atan2((y1 - cyp) / ry, (x1 - cxp) / rx);
            var sweep = Math.Atan2((-y1 - cyp) / ry, (-x1 - cxp) / rx) - start;
            if (v[4] < Epsilon && sweep > 0d)
            {
                sweep -= 2d * Math.PI;
            }
            else if (v[4] >= Epsilon && sweep < 0d)
            {
                sweep += 2d * Math.PI;
            }

            var steps = Math.Clamp((int)Math.Ceiling(Math.Abs(sweep) * Math.Max(rx, ry) * scale / 3d), 6, MaxSegments);
            for (var step = 1; step <= steps; step++)
            {
                var angle = start + (sweep * step / steps);
                var (px, py) = (rx * Math.Cos(angle), ry * Math.Sin(angle));
                _current!.Add(((cosPhi * px) - (sinPhi * py) + cx, (sinPhi * px) + (cosPhi * py) + cy));
            }

            _points += steps;
            _cursor = _cursor with { X = x, Y = y, ControlX = x, ControlY = y, Previous = 'A' };
            return true;
        }
    }
}
