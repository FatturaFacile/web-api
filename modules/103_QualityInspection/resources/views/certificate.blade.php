@php
    $t = static fn (string $key): string => $text['QI.PDF.'.$key] ?? $key;
    $fmt = static fn (?float $value): string => $value === null ? '–' : rtrim(rtrim(number_format($value, 5, '.', ''), '0'), '.');
    $is31 = $type === '3.1';
@endphp
<!DOCTYPE html>
<html lang="{{ $language }}">
<head>
    <meta charset="utf-8">
    <title>{{ $t($is31 ? 'TITLE_31' : 'TITLE_21') }} {{ $number }}</title>
    <style>
        body { font-family: DejaVu Sans, sans-serif; font-size: 10px; color: #1f2937; }
        h1 { font-size: 18px; margin: 0 0 2px 0; color: #0f172a; }
        h2 { font-size: 12px; margin: 14px 0 6px 0; padding-bottom: 2px; border-bottom: 1px solid #94a3b8; color: #0f172a; }
        .subtitle { color: #475569; margin-bottom: 10px; }
        table { width: 100%; border-collapse: collapse; margin-bottom: 6px; }
        th, td { border: 1px solid #cbd5e1; padding: 3px 5px; text-align: left; vertical-align: top; }
        th { background: #f1f5f9; }
        td.num, th.num { text-align: right; }
        .pass { color: #166534; font-weight: bold; }
        .fail { color: #b91c1c; font-weight: bold; }
        .meta td { border: none; padding: 1px 4px; }
        .sign { margin-top: 28px; }
        .sign td { border: none; width: 50%; padding-top: 26px; border-top: 1px solid #64748b; }
        .note { margin-top: 8px; padding: 6px; background: #fef3c7; border: 1px solid #fcd34d; }
    </style>
</head>
<body>
    <h1>{{ $t($is31 ? 'TITLE_31' : 'TITLE_21') }}</h1>
    <div class="subtitle">EN 10204 {{ $type }} · {{ $t('NUMBER') }} {{ $number }} · {{ $t('DATE') }} {{ $issuedAt }}</div>

    <table class="meta">
        <tr><td><strong>{{ $t('COMPANY') }}</strong></td><td>{{ $company }}</td><td><strong>{{ $t('INSPECTION') }}</strong></td><td>{{ $inspection->number }}</td></tr>
        <tr><td><strong>{{ $t('PRODUCT') }}</strong></td><td>{{ $product?->sku }} {{ $product?->name }}</td><td><strong>{{ $t('LOT') }}</strong></td><td>{{ $inspection->lot_code ?? '–' }}</td></tr>
        <tr><td><strong>{{ $t('QUANTITY') }}</strong></td><td>{{ $fmt((float) $inspection->lot_quantity) }}</td><td><strong>{{ $t('SOURCE') }}</strong></td><td>{{ $inspection->source_reference ?? '–' }}</td></tr>
    </table>

    <h2>{{ $t('STATEMENT') }}</h2>
    <p>{{ $t($is31 ? 'STATEMENT_31' : 'STATEMENT_21') }}</p>

    @if ($is31)
        <h2>{{ $t('RESULTS') }}</h2>
        <table>
            <thead>
                <tr>
                    <th>{{ $t('PARAMETER') }}</th>
                    <th class="num">{{ $t('NOMINAL') }}</th>
                    <th class="num">{{ $t('LSL') }}</th>
                    <th class="num">{{ $t('USL') }}</th>
                    <th>{{ $t('UNIT') }}</th>
                    <th class="num">{{ $t('SAMPLES') }}</th>
                    <th class="num">{{ $t('MIN') }}</th>
                    <th class="num">{{ $t('MEAN') }}</th>
                    <th class="num">{{ $t('MAX') }}</th>
                    <th>{{ $t('RESULT') }}</th>
                </tr>
            </thead>
            <tbody>
                @foreach ($rows as $row)
                    <tr>
                        <td>{{ $row['name'] }}</td>
                        <td class="num">{{ $row['quantitative'] ? $fmt($row['nominal']) : '–' }}</td>
                        <td class="num">{{ $row['quantitative'] ? $fmt($row['lsl']) : '–' }}</td>
                        <td class="num">{{ $row['quantitative'] ? $fmt($row['usl']) : '–' }}</td>
                        <td>{{ $row['unit'] }}</td>
                        <td class="num">{{ $row['count'] }}</td>
                        <td class="num">{{ $fmt($row['min']) }}</td>
                        <td class="num">{{ $fmt($row['mean']) }}</td>
                        <td class="num">{{ $fmt($row['max']) }}</td>
                        <td class="{{ $row['passed'] ? 'pass' : 'fail' }}">{{ $t($row['passed'] ? 'PASS' : 'FAIL') }}</td>
                    </tr>
                @endforeach
            </tbody>
        </table>
    @endif

    @if ($inspection->result === 'conditional_pass')
        <div class="note"><strong>{{ $t('CONCESSION') }}:</strong> {{ $inspection->concession_notes }}</div>
    @endif

    <table class="sign">
        <tr>
            <td>{{ $t('INSPECTOR') }}: {{ $inspector ?? '–' }}<br>{{ $inspection->completed_at?->format('d.m.Y') }}</td>
            <td>{{ $t('SIGNATURE') }}</td>
        </tr>
    </table>
</body>
</html>
