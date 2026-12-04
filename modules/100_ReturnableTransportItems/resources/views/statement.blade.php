<!DOCTYPE html>
<html lang="{{ $language }}">
<head>
    <meta charset="utf-8">
    <title>{{ $phrases['TITLE'] ?? '' }}</title>
    <style>
        body { font-family: DejaVu Sans, sans-serif; font-size: 9px; color: #111; }
        h1 { font-size: 15px; margin-bottom: 2px; }
        h2 { font-size: 11px; margin: 12px 0 4px; }
        table { width: 100%; border-collapse: collapse; margin-bottom: 8px; }
        th, td { border: 1px solid #bbb; padding: 3px 4px; text-align: left; }
        th { background: #f0f0f0; }
        .num { text-align: right; }
        .overdue { color: #b00020; font-weight: bold; }
    </style>
</head>
<body>
    <h1>{{ $phrases['TITLE'] ?? '' }}</h1>
    <p>{{ $statement['counterparty']['name'] }} &middot; {{ $phrases['AS_OF'] ?? '' }} {{ $statement['as_of'] }}</p>

    <h2>{{ $phrases['SECTION_SUMMARY'] ?? '' }}</h2>
    <table>
        <thead>
            <tr>
                <th>{{ $phrases['COL_TYPE'] ?? '' }}</th>
                <th class="num">{{ $phrases['COL_QUANTITY'] ?? '' }}</th>
                <th class="num">{{ $phrases['COL_OVERDUE_QUANTITY'] ?? '' }}</th>
                <th class="num">{{ $phrases['COL_ACCRUED'] ?? '' }}</th>
            </tr>
        </thead>
        <tbody>
            @foreach ($statement['summary'] as $row)
                <tr>
                    <td>{{ $row['container_type_code'] }} &ndash; {{ $row['container_type_name'] }}</td>
                    <td class="num">{{ rtrim(rtrim(number_format($row['quantity'], 3, '.', ''), '0'), '.') }}</td>
                    <td class="num">{{ rtrim(rtrim(number_format($row['overdue_quantity'], 3, '.', ''), '0'), '.') }}</td>
                    <td class="num">{{ number_format($row['accrued'], 2, '.', '') }} {{ $row['currency'] }}</td>
                </tr>
            @endforeach
        </tbody>
    </table>

    <h2>{{ $phrases['SECTION_DETAIL'] ?? '' }}</h2>
    <table>
        <thead>
            <tr>
                <th>{{ $phrases['COL_MOVEMENT'] ?? '' }}</th>
                <th>{{ $phrases['COL_TYPE'] ?? '' }}</th>
                <th>{{ $phrases['COL_SERIAL'] ?? '' }}</th>
                <th class="num">{{ $phrases['COL_QUANTITY'] ?? '' }}</th>
                <th>{{ $phrases['COL_SINCE'] ?? '' }}</th>
                <th>{{ $phrases['COL_FREE_UNTIL'] ?? '' }}</th>
                <th class="num">{{ $phrases['COL_DAYS_LEFT'] ?? '' }}</th>
                <th class="num">{{ $phrases['COL_ACCRUED'] ?? '' }}</th>
            </tr>
        </thead>
        <tbody>
            @foreach ($statement['lines'] as $line)
                <tr>
                    <td>{{ $line['movement_number'] }}</td>
                    <td>{{ $line['container_type_code'] }}</td>
                    <td>{{ $line['serial_number'] }}</td>
                    <td class="num">{{ rtrim(rtrim(number_format($line['quantity'], 3, '.', ''), '0'), '.') }}</td>
                    <td>{{ $line['since'] }}</td>
                    <td>{{ $line['free_until'] }}</td>
                    <td class="num {{ $line['is_overdue'] ? 'overdue' : '' }}">{{ $line['days_remaining'] }}</td>
                    <td class="num">{{ number_format($line['accrued'], 2, '.', '') }} {{ $line['currency'] }}</td>
                </tr>
            @endforeach
        </tbody>
    </table>

    <h2>{{ $phrases['SECTION_AGING'] ?? '' }}</h2>
    <table>
        <thead>
            <tr>
                @foreach ($statement['aging'] as $bucket => $quantity)
                    <th class="num">{{ $phrases['BUCKET_'.strtoupper($bucket)] ?? $bucket }}</th>
                @endforeach
            </tr>
        </thead>
        <tbody>
            <tr>
                @foreach ($statement['aging'] as $quantity)
                    <td class="num">{{ rtrim(rtrim(number_format($quantity, 3, '.', ''), '0'), '.') ?: '0' }}</td>
                @endforeach
            </tr>
        </tbody>
    </table>

    <p>{{ $phrases['NOTE'] ?? '' }}</p>
</body>
</html>
