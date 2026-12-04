<!DOCTYPE html>
<html lang="{{ $language }}">
<head>
    <meta charset="utf-8">
    <title>{{ $title }}</title>
    <style>
        body { font-family: DejaVu Sans, sans-serif; font-size: 9px; color: #1f2937; }
        h1 { font-size: 16px; margin: 0 0 4px 0; color: #1e3a8a; }
        h2 { font-size: 11px; margin: 14px 0 5px 0; padding-bottom: 2px; border-bottom: 1px solid #93c5fd; color: #1e3a8a; }
        table { width: 100%; border-collapse: collapse; margin-bottom: 6px; }
        th, td { border: 1px solid #d1d5db; padding: 3px 5px; text-align: left; vertical-align: top; }
        th { background: #eff6ff; }
        .meta td { border: none; padding: 1px 4px 1px 0; }
    </style>
</head>
<body>
    <h1>{{ $title }}</h1>
    <table class="meta">
        @foreach ($meta as $label => $value)
            <tr><td><strong>{{ $label }}</strong></td><td>{{ $value }}</td></tr>
        @endforeach
    </table>
    @foreach ($tables as $table)
        <h2>{{ $table['title'] }}</h2>
        <table>
            <thead>
                <tr>
                    @foreach ($table['headers'] as $header)
                        <th>{{ $header }}</th>
                    @endforeach
                </tr>
            </thead>
            <tbody>
                @foreach ($table['rows'] as $row)
                    <tr>
                        @foreach ($row as $cell)
                            <td>{{ is_bool($cell) ? ($cell ? '✓' : '✗') : $cell }}</td>
                        @endforeach
                    </tr>
                @endforeach
            </tbody>
        </table>
    @endforeach
</body>
</html>
