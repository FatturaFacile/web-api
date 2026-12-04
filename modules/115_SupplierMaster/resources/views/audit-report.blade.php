<!DOCTYPE html>
<html lang="{{ $locale }}">
<head>
    <meta charset="utf-8">
    <style>
        body { font-family: DejaVu Sans, sans-serif; font-size: 8px; }
        h1 { font-size: 15px; margin-bottom: 4px; }
        table { width: 100%; border-collapse: collapse; margin-bottom: 12px; }
        th, td { border-bottom: 1px solid #ccc; padding: 3px 4px; text-align: left; vertical-align: top; }
        th { background: #f2f2f2; }
        .meta td { border: 0; padding: 1px 4px; }
        .blocked { color: #b00020; font-weight: bold; }
    </style>
</head>
<body>
<h1>{{ $labels['title'] }}</h1>
<table class="meta">
    <tr><td>{{ $labels['company'] }}</td><td>{{ $report['meta']['company'] }}</td></tr>
    <tr><td>{{ $labels['generated_at'] }}</td><td>{{ $report['meta']['generated_at'] }}</td></tr>
    <tr><td>{{ $labels['generated_by'] }}</td><td>{{ $report['meta']['user'] }}</td></tr>
    <tr><td>{{ $labels['filters'] }}</td><td>{{ $report['meta']['filters'] }}</td></tr>
</table>
<table>
    <thead>
    <tr>
        <th>{{ $labels['code'] }}</th>
        <th>{{ $labels['company_name'] }}</th>
        <th>{{ $labels['country'] }}</th>
        <th>{{ $labels['status'] }}</th>
        <th>{{ $labels['uid'] }} / {{ $labels['partita_iva'] }}</th>
        <th>{{ $labels['rating_score'] }}</th>
        <th>{{ $labels['rating_tier'] }}</th>
        <th>{{ $labels['po_blocked'] }}</th>
        <th>{{ $labels['certifications'] }}</th>
        <th>{{ $labels['rating_history'] }}</th>
    </tr>
    </thead>
    <tbody>
    @foreach ($report['suppliers'] as $supplier)
        <tr>
            <td>{{ $supplier['supplier_code'] }}</td>
            <td>{{ $supplier['company_name'] }}</td>
            <td>{{ $supplier['country_code'] }}</td>
            <td>{{ __('supplier_master.master_status.'.$supplier['master_status'], [], $locale) }}</td>
            <td>{{ $supplier['uid_number'] ?? $supplier['partita_iva'] }}</td>
            <td>{{ $supplier['rating_score'] === null ? '' : number_format($supplier['rating_score'], 2, '.', '') }}</td>
            <td>{{ $supplier['rating_tier'] }}</td>
            <td class="{{ $supplier['po_blocked'] ? 'blocked' : '' }}">{{ $supplier['po_blocked'] ? $labels['yes'] : $labels['no'] }}</td>
            <td>
                @foreach ($supplier['matrix'] as $type => $cell)
                    {{ __('supplier_master.document_type.'.$type, [], $locale) }}: {{ __('supplier_master.certification_state.'.$cell['state'], [], $locale) }}{{ $cell['expires_at'] ? ' ('.$cell['expires_at'].')' : '' }}<br>
                @endforeach
            </td>
            <td>
                @foreach ($supplier['history'] as $point)
                    {{ $point['date'] }} {{ number_format($point['score'], 2, '.', '') }} {{ $point['tier'] }}<br>
                @endforeach
            </td>
        </tr>
    @endforeach
    </tbody>
</table>
</body>
</html>
