<!DOCTYPE html>
<html>
<head>
    <meta charset="utf-8">
    <title>{{ $text['TITLE'] ?? '' }}</title>
    <style>
        body { font-family: DejaVu Sans, sans-serif; font-size: 7px; color: #111; }
        h1 { font-size: 13px; }
        table { width: 100%; border-collapse: collapse; }
        th, td { border: 1px solid #bbb; padding: 2px 3px; text-align: left; word-break: break-all; }
    </style>
</head>
<body>
    <h1>{{ $text['TITLE'] ?? '' }}</h1>
    <p>{{ $text['LEGAL_BASIS'] ?? '' }} &middot; {{ $generatedAt }}</p>
    <table>
        <thead>
            <tr>
                @foreach ($columns as $column)
                    <th>{{ $text['COL_'.strtoupper($column)] ?? '' }}</th>
                @endforeach
            </tr>
        </thead>
        <tbody>
            @foreach ($rows as $row)
                <tr>
                    @foreach ($row as $value)
                        <td>{{ $value }}</td>
                    @endforeach
                </tr>
            @endforeach
        </tbody>
    </table>
</body>
</html>
