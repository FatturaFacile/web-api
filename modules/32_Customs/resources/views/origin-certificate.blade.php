<!DOCTYPE html>
<html lang="it">
<head>
    <meta charset="utf-8">
    <title>{{ $certificate->certificate_number }}</title>
    <style>
        body { font-family: DejaVu Sans, sans-serif; font-size: 9px; color: #111; }
        h1 { font-size: 14px; margin: 0 0 8px; }
        table { width: 100%; border-collapse: collapse; margin-bottom: 8px; }
        th, td { border: 1px solid #333; padding: 4px 5px; text-align: left; vertical-align: top; }
        th { background: #eee; font-weight: bold; }
        td.number, th.number { text-align: right; }
        .sub { color: #555; font-weight: normal; }
        .mark { border: 3px solid #b00; color: #b00; font-size: 22px; font-weight: bold; text-align: center; padding: 6px; margin-bottom: 8px; }
        .box { border: 1px solid #333; padding: 5px; margin-bottom: 8px; }
        .small { font-size: 8px; color: #444; }
    </style>
</head>
<body>
    @if ($statusKey !== null)
        <div class="mark">{{ $labels[$statusKey][0] }} / {{ $labels[$statusKey][1] }}</div>
    @endif

    <h1>{{ $labels[$titleKey][0] }}<br><span class="sub">{{ $labels[$titleKey][1] }}</span></h1>

    <table>
        <tr>
            <th>{{ $labels['exporter'][0] }}<br><span class="sub">{{ $labels['exporter'][1] }}</span></th>
            <td>
                {{ $certificate->exporter_name }}<br>
                {{ $certificate->exporter_address }}<br>
                {{ $certificate->exporter_country }}<br>
                <span class="small">{{ $labels['identifier'][0] }}: {{ $certificate->exporter_identifier ?? '-' }}</span>
            </td>
            <th>{{ $labels['number'][0] }}<br><span class="sub">{{ $labels['number'][1] }}</span></th>
            <td>
                <strong>{{ $certificate->certificate_number }}</strong><br>
                @if ($certificate->agreement_code)
                    <span class="small">{{ $labels['agreement'][0] }}: {{ $certificate->agreement_code }}</span><br>
                @endif
                @if ($replacesNumber)
                    <span class="small">{{ $labels['replaces'][0] }} {{ $replacesNumber }}</span>
                @endif
            </td>
        </tr>
        <tr>
            <th>{{ $labels['consignee'][0] }}<br><span class="sub">{{ $labels['consignee'][1] }}</span></th>
            <td>{{ $certificate->consignee_name }}<br>{{ $certificate->consignee_address }}<br>{{ $certificate->consignee_country }}</td>
            <th>{{ $labels['origin_country'][0] }}<br><span class="sub">{{ $labels['origin_country'][1] }}</span></th>
            <td>{{ $certificate->origin_country }}</td>
        </tr>
        <tr>
            <th>{{ $labels['transport'][0] }}<br><span class="sub">{{ $labels['transport'][1] }}</span></th>
            <td>{{ $certificate->transport_details ?? '-' }}</td>
            <th>{{ $labels['destination_country'][0] }}<br><span class="sub">{{ $labels['destination_country'][1] }}</span></th>
            <td>{{ $certificate->destination_country }}</td>
        </tr>
        <tr>
            <th>{{ $labels['remarks'][0] }}<br><span class="sub">{{ $labels['remarks'][1] }}</span></th>
            <td colspan="3">{{ $certificate->remarks ?? '-' }}</td>
        </tr>
    </table>

    <table>
        <thead>
            <tr>
                <th>#</th>
                <th>{{ $labels['goods'][0] }} / {{ $labels['goods'][1] }}</th>
                <th>{{ $labels['hs_code'][0] }} / {{ $labels['hs_code'][1] }}</th>
                <th>{{ $labels['criterion'][0] }} / {{ $labels['criterion'][1] }}</th>
                <th class="number">{{ $labels['quantity'][0] }} / {{ $labels['quantity'][1] }}</th>
                <th class="number">{{ $labels['gross'][0] }} / {{ $labels['gross'][1] }}</th>
                <th class="number">{{ $labels['value'][0] }} ({{ $certificate->currency }})</th>
            </tr>
        </thead>
        <tbody>
            @foreach ($certificate->lines as $line)
                <tr>
                    <td>{{ $line->line_number }}</td>
                    <td>{{ $line->description }}</td>
                    <td>{{ $line->hs_code }}</td>
                    <td>{{ $line->origin_criterion }}@if ($line->origin_criterion_detail) ({{ $line->origin_criterion_detail }})@endif</td>
                    <td class="number">{{ rtrim(rtrim((string) $line->quantity, '0'), '.') }} {{ $line->unit }}</td>
                    <td class="number">{{ $line->gross_weight_kg ?? '-' }}</td>
                    <td class="number">{{ $line->value }}</td>
                </tr>
            @endforeach
        </tbody>
        <tfoot>
            <tr>
                <th colspan="5"></th>
                <th class="number">{{ $totalGross }}</th>
                <th class="number">{{ $totalValue }}</th>
            </tr>
        </tfoot>
    </table>

    <table>
        <tr>
            <th>{{ $labels['invoice'][0] }}<br><span class="sub">{{ $labels['invoice'][1] }}</span></th>
            <td>{{ $certificate->invoice_number ?? '-' }} {{ $certificate->invoice_date?->format('Y-m-d') }}</td>
            <th>{{ $labels['valid_until'][0] }} / {{ $labels['valid_until'][1] }}</th>
            <td>{{ $certificate->valid_until->format('Y-m-d') }}</td>
        </tr>
        <tr>
            <th>{{ $labels['authority'][0] }}<br><span class="sub">{{ $labels['authority'][1] }}</span></th>
            <td>{{ $certificate->issuing_authority }}</td>
            <th>{{ $labels['place_date'][0] }} / {{ $labels['place_date'][1] }}</th>
            <td>{{ $certificate->issuing_place }} {{ $certificate->issued_on->format('Y-m-d') }}</td>
        </tr>
    </table>

    <div class="box">
        <strong>{{ $labels['declaration'][0] }} / {{ $labels['declaration'][1] }}</strong>
        @foreach ($languages as $language)
            <p>{{ $labels['declaration_text'][$loop->index] }}</p>
        @endforeach
        <p>{{ $certificate->issuing_place }}, {{ $certificate->issued_on->format('Y-m-d') }} &mdash; {{ $certificate->exporter_name }}</p>
    </div>
</body>
</html>
