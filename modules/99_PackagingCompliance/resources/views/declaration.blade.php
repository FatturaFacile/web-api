<!DOCTYPE html>
<html>
<head>
    <meta charset="utf-8">
    <style>
        body { font-family: DejaVu Sans, sans-serif; font-size: 11px; color: #222; }
        h1 { font-size: 16px; margin-bottom: 2px; }
        .meta { color: #555; margin-bottom: 12px; }
        table { width: 100%; border-collapse: collapse; }
        th, td { border: 1px solid #bbb; padding: 4px 6px; }
        th { background: #f0f0f0; text-align: left; }
        td.n { text-align: right; }
        tfoot td { font-weight: bold; background: #fafafa; }
    </style>
</head>
<body>
<h1>{{ $form }}</h1>
<div class="meta">
    {{ $tenant?->legal_name ?? $tenant?->name }} — {{ $text['PERIOD'] ?? '' }}: {{ $declaration->period_start->format('Y-m-d') }} / {{ $declaration->period_end->format('Y-m-d') }}
</div>
<table>
    <thead>
    <tr>
        <th>{{ $text['COL_CODE'] ?? '' }}</th>
        <th>{{ $text['COL_MATERIAL'] ?? '' }}</th>
        <th>{{ $text['COL_WEIGHT_KG'] ?? '' }}</th>
        <th>{{ $text['COL_WEIGHT_TONS'] ?? '' }}</th>
        <th>{{ $text['COL_UNITS'] ?? '' }}</th>
        <th>{{ $text['COL_EXEMPT_AMOUNT'] ?? '' }}</th>
        <th>{{ $text['COL_NET_WEIGHT_KG'] ?? '' }}</th>
        <th>{{ $text['COL_CONTRIBUTION'] ?? '' }} ({{ $declaration->currency }})</th>
    </tr>
    </thead>
    <tbody>
    @foreach ($declaration->lines as $line)
        <tr>
            <td>{{ $line->tariff_code }}</td>
            <td>{{ $line->material }}</td>
            <td class="n">{{ number_format((float) $line->total_weight_kg, 3, '.', "'") }}</td>
            <td class="n">{{ number_format((float) $line->total_weight_tons, 6, '.', "'") }}</td>
            <td class="n">{{ number_format((float) $line->total_units, 0, '.', "'") }}</td>
            <td class="n">{{ number_format((float) $line->exempt_amount, 2, '.', "'") }}</td>
            <td class="n">{{ number_format((float) $line->net_weight_kg, 3, '.', "'") }}</td>
            <td class="n">{{ number_format((float) $line->contribution_amount, 2, '.', "'") }}</td>
        </tr>
    @endforeach
    </tbody>
    <tfoot>
    <tr>
        <td colspan="2">{{ $text['TOTAL'] ?? '' }}</td>
        <td class="n">{{ number_format((float) $declaration->total_weight_kg, 3, '.', "'") }}</td>
        <td></td>
        <td class="n">{{ number_format((float) $declaration->total_units, 0, '.', "'") }}</td>
        <td class="n">{{ number_format((float) $declaration->exempt_amount, 2, '.', "'") }}</td>
        <td></td>
        <td class="n">{{ number_format((float) $declaration->total_amount, 2, '.', "'") }}</td>
    </tr>
    </tfoot>
</table>
<div class="meta" style="margin-top: 10px">{{ $generatedAt }}</div>
</body>
</html>
