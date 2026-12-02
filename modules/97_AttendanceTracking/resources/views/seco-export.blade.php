<!DOCTYPE html>
<html lang="{{ app()->getLocale() }}">
<head>
    <meta charset="utf-8">
    <title>{{ $title }}</title>
    <style>
        @page { margin: 24px 18px; }
        body { font-family: DejaVu Sans, sans-serif; font-size: 7px; color: #1f2937; }
        h1 { font-size: 14px; margin: 0 0 2px 0; color: #0f172a; }
        h2 { font-size: 10px; margin: 10px 0 4px 0; color: #0f172a; }
        p { margin: 0 0 4px 0; }
        table { width: 100%; border-collapse: collapse; margin-top: 6px; }
        th, td { border: 1px solid #cbd5e1; padding: 2px 3px; text-align: left; vertical-align: top; }
        th { background: #e2e8f0; }
    </style>
</head>
<body>
    <h1>{{ $title }}</h1>
    <p>{{ $legalBasis }}</p>
    <p>{{ $labels['period'] }}: {{ $from }} – {{ $to }} · {{ $labels['generated'] }}: {{ $generatedAt }} · {{ $labels['rows'] }}: {{ count($rows) }}</p>
    <table>
        <thead>
            <tr>
                @foreach ($headings as $heading)
                    <th>{{ $heading }}</th>
                @endforeach
            </tr>
        </thead>
        <tbody>
            @foreach ($rows as $row)
                <tr>
                    @foreach ($columns as $column)
                        <td>{{ $row[$column] ?? '' }}</td>
                    @endforeach
                </tr>
            @endforeach
        </tbody>
    </table>

    @if (! empty($rectificationLog))
        <h2>Rectification &amp; Audit Log</h2>
        <table>
            <thead>
                <tr>
                    <th>Performed At</th>
                    <th>Employee</th>
                    <th>Action</th>
                    <th>Reason</th>
                </tr>
            </thead>
            <tbody>
                @foreach ($rectificationLog as $entry)
                    <tr>
                        <td>{{ $entry['performed_at'] ?? '' }}</td>
                        <td>{{ $entry['employee_name'] ?? '' }}</td>
                        <td>{{ $entry['action'] ?? '' }}</td>
                        <td>{{ $entry['reason'] ?? '' }}</td>
                    </tr>
                @endforeach
            </tbody>
        </table>
    @endif
</body>
</html>
