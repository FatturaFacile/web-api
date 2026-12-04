<!DOCTYPE html>
<html lang="{{ app()->getLocale() }}">
<head>
    <meta charset="utf-8">
    <title>{{ $title }} ({{ $month }})</title>
    <style>
        @page { margin: 24px 18px; }
        body { font-family: DejaVu Sans, sans-serif; font-size: 7px; color: #1f2937; }
        h1 { font-size: 14px; margin: 0 0 2px 0; color: #0f172a; }
        p { margin: 0 0 4px 0; }
        table { width: 100%; border-collapse: collapse; margin-top: 8px; }
        th, td { border: 1px solid #cbd5e1; padding: 2px 3px; text-align: left; vertical-align: top; }
        th { background: #e2e8f0; }
        tfoot td { font-weight: bold; background: #f8fafc; }
    </style>
</head>
<body>
    <h1>{{ $title }} — {{ $month }}</h1>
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
        <tfoot>
            <tr>
                <td colspan="3">TOTAL ({{ $totals['employees'] ?? 0 }})</td>
                <td>{{ $totals['days_worked'] ?? 0 }}</td>
                <td>{{ $totals['absence_days'] ?? 0 }}</td>
                <td>{{ $totals['ordinary_minutes'] ?? 0 }}</td>
                <td>{{ $totals['overtime_minutes'] ?? 0 }}</td>
                <td>{{ $totals['break_minutes'] ?? 0 }}</td>
                <td>{{ $totals['night_minutes'] ?? 0 }}</td>
                <td>{{ $totals['sunday_holiday_minutes'] ?? 0 }}</td>
                <td>{{ $totals['total_worked_minutes'] ?? 0 }}</td>
                <td>{{ $totals['meal_vouchers'] ?? 0 }}</td>
                <td></td>
            </tr>
        </tfoot>
    </table>
</body>
</html>
