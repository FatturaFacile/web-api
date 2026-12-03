<!DOCTYPE html>
<html lang="{{ app()->getLocale() }}">
<head>
    <meta charset="utf-8">
    <title>{{ $title }}</title>
    <style>
        body { font-family: DejaVu Sans, sans-serif; font-size: 10px; color: #1f2937; }
        h1 { font-size: 18px; margin: 0 0 4px 0; color: #0f172a; }
        h2 { font-size: 12px; margin: 16px 0 6px 0; padding-bottom: 2px; border-bottom: 1px solid #94a3b8; color: #0f172a; }
        table { width: 100%; border-collapse: collapse; margin-bottom: 6px; }
        th, td { border: 1px solid #d1d5db; padding: 3px 5px; text-align: left; vertical-align: top; word-break: break-all; }
        th { background: #f1f5f9; }
    </style>
</head>
<body>
    <h1>{{ $title }}</h1>
    <p>
        {{ __('industrial_iot.reports.period') }}: {{ $report['period']['from'] }} – {{ $report['period']['to'] }}<br>
        {{ __('industrial_iot.reports.generated_at') }}: {{ $report['generated_at'] }}
    </p>

    <h2>{{ __('industrial_iot.reports.summary_heading') }}</h2>
    <table>
        <tbody>
        @foreach ($report['summary'] as $key => $value)
            <tr>
                <th>{{ __('industrial_iot.reports.summary.'.$key) }}</th>
                <td>{{ is_bool($value) ? ($value ? __('industrial_iot.reports.yes') : __('industrial_iot.reports.no')) : ($value ?? '') }}</td>
            </tr>
        @endforeach
        </tbody>
    </table>

    @php($current = null)
    @foreach ($rows as [$section, $key, $value])
        @continue(in_array($section, ['meta', 'summary'], true))
        @if ($section !== $current)
            @if ($current !== null)
                </tbody></table>
            @endif
            <h2>{{ __('industrial_iot.reports.sections.'.$section) }}</h2>
            <table><tbody>
            @php($current = $section)
        @endif
        <tr><th>{{ $key }}</th><td>{{ $value }}</td></tr>
    @endforeach
    @if ($current !== null)
        </tbody></table>
    @endif
</body>
</html>
