<!DOCTYPE html>
<html lang="{{ $doc['language'] }}">
<head>
    <meta charset="utf-8">
    <title>{{ $title }} {{ $doc['number'] }}</title>
    <style>
        body { font-family: DejaVu Sans, sans-serif; font-size: 10px; color: #1a1a1a; }
        h1 { font-size: 16px; margin: 0 0 4px 0; }
        .muted { color: #555; }
        .statement { border: 1px solid #333; padding: 8px; margin: 10px 0; background: #f5f5f5; }
        .parties { width: 100%; border-collapse: collapse; margin-bottom: 10px; }
        .parties td { width: 50%; vertical-align: top; padding: 6px; border: 1px solid #ccc; }
        .meta { width: 100%; border-collapse: collapse; margin-bottom: 10px; }
        .meta td { padding: 3px 6px; border-bottom: 1px solid #e2e2e2; }
        table.lines, table.vat, table.totals { width: 100%; border-collapse: collapse; margin-bottom: 10px; }
        table.lines th, table.vat th { background: #e9e9e9; text-align: left; padding: 4px; border: 1px solid #bbb; }
        table.lines td, table.vat td { padding: 4px; border: 1px solid #ccc; }
        .num { text-align: right; }
        table.totals td { padding: 3px 6px; }
        table.totals .grand td { font-weight: bold; border-top: 2px solid #333; }
        .footer { margin-top: 14px; font-size: 9px; color: #444; }
    </style>
</head>
<body>
    <h1>{{ $title }}</h1>
    <div class="muted">{{ $labels['number'] }}: <strong>{{ $doc['number'] }}</strong> &middot; {{ $labels['date'] }}: {{ $date($doc['date']) }}</div>

    <div class="statement">
        <strong>{{ $doc['legal']['statement'] }}</strong>
        @if ($isSwiss)
            <br>{{ __('self_billing.document.ch_liability', [], $doc['language']) }}
            <br>{{ __('self_billing.document.ch_objection', [], $doc['language']) }}
        @else
            <br>{{ __('self_billing.document.it_courtesy', [], $doc['language']) }}
        @endif
    </div>

    <table class="parties">
        <tr>
            <td>
                <strong>{{ $labels['supplier'] }}</strong><br>
                {{ $doc['supplier']['name'] }}<br>
                {{ $doc['supplier']['street'] }}<br>
                {{ $doc['supplier']['postal_code'] }} {{ $doc['supplier']['city'] }} {{ $doc['supplier']['country'] }}<br>
                @if ($isSwiss && $doc['supplier']['uid'])
                    {{ $labels['uid'] }}: {{ $doc['supplier']['uid'] }} {{ $labels['vat_suffix'] }}<br>
                @elseif ($doc['supplier']['vat_number'])
                    {{ $labels['vat_number'] }}: {{ $doc['supplier']['vat_number'] }}<br>
                @endif
                @if (! $isSwiss && $doc['supplier']['fiscal_code'])
                    {{ $labels['fiscal_code'] }}: {{ $doc['supplier']['fiscal_code'] }}
                @endif
            </td>
            <td>
                <strong>{{ $labels['issuer'] }}</strong><br>
                {{ $doc['issuer']['name'] }}<br>
                {{ $doc['issuer']['street'] }}<br>
                {{ $doc['issuer']['postal_code'] }} {{ $doc['issuer']['city'] }} {{ $doc['issuer']['country'] }}<br>
                @if ($isSwiss && $doc['issuer']['uid'])
                    {{ $labels['uid'] }}: {{ $doc['issuer']['uid'] }} {{ $labels['vat_suffix'] }}
                @elseif ($doc['issuer']['vat_number'])
                    {{ $labels['vat_number'] }}: {{ $doc['issuer']['vat_number'] }}
                @endif
            </td>
        </tr>
    </table>

    <table class="meta">
        <tr><td>{{ $labels['agreement'] }}</td><td>{{ $doc['agreement']['number'] }}@if ($doc['agreement']['signed_on']) ({{ $date($doc['agreement']['signed_on']) }})@endif</td></tr>
        <tr><td>{{ $labels['period'] }}</td><td>{{ $date($doc['period']['from']) }} &ndash; {{ $date($doc['period']['to']) }}</td></tr>
        <tr><td>{{ $labels['performance_date'] }}</td><td>{{ $date($doc['performance_date']) }}</td></tr>
        <tr><td>{{ $labels['currency'] }}</td><td>{{ $doc['currency'] }}</td></tr>
    </table>

    <table class="lines">
        <thead>
            <tr>
                <th>#</th>
                <th>{{ $labels['description'] }}</th>
                <th class="num">{{ $labels['quantity'] }}</th>
                <th>{{ $labels['unit'] }}</th>
                <th class="num">{{ $labels['unit_price'] }}</th>
                <th class="num">{{ $labels['vat_rate'] }}</th>
                <th class="num">{{ $labels['net_amount'] }}</th>
            </tr>
        </thead>
        <tbody>
            @foreach ($doc['lines'] as $line)
                <tr>
                    <td>{{ $line['line_number'] }}</td>
                    <td>{{ $line['description'] }}@if ($line['reference']) <span class="muted">({{ $line['reference'] }})</span>@endif</td>
                    <td class="num">{{ $line['quantity'] }}</td>
                    <td>{{ $line['uom'] }}</td>
                    <td class="num">{{ $money($line['unit_price']) }}</td>
                    <td class="num">{{ $rate($line['vat_rate']) }}</td>
                    <td class="num">{{ $money($line['net_amount']) }}</td>
                </tr>
            @endforeach
        </tbody>
    </table>

    <table class="vat">
        <thead>
            <tr>
                <th>{{ $labels['vat_rate'] }}</th>
                <th class="num">{{ $labels['taxable_amount'] }}</th>
                <th class="num">{{ $labels['vat_amount'] }}</th>
            </tr>
        </thead>
        <tbody>
            @foreach ($doc['vat_breakdown'] as $row)
                <tr>
                    <td>{{ $rate($row['rate']) }}@if ($row['nature']) ({{ $row['nature'] }})@endif</td>
                    <td class="num">{{ $money($row['taxable']) }}</td>
                    <td class="num">{{ $money($row['tax']) }}</td>
                </tr>
            @endforeach
        </tbody>
    </table>

    <table class="totals">
        <tr><td class="num">{{ $labels['total_net'] }}</td><td class="num" style="width:110px">{{ $money($doc['totals']['net']) }}</td></tr>
        <tr><td class="num">{{ $labels['total_vat'] }}</td><td class="num">{{ $money($doc['totals']['tax']) }}</td></tr>
        <tr class="grand"><td class="num">{{ $labels['total_gross'] }} ({{ $doc['currency'] }})</td><td class="num">{{ $money($doc['totals']['gross']) }}</td></tr>
    </table>

    <table class="meta">
        <tr><td>{{ $labels['payment_due'] }}</td><td>{{ $date($doc['payment']['due_date']) }}</td></tr>
        @if ($doc['payment']['iban'] || $doc['payment']['qr_iban'])
            <tr><td>{{ $doc['payment']['qr_iban'] ? $labels['qr_iban'] : $labels['iban'] }}</td><td>{{ $doc['payment']['qr_iban'] ?: $doc['payment']['iban'] }}</td></tr>
        @endif
        @if ($doc['payment']['reference'])
            <tr><td>{{ $labels['payment_reference'] }} ({{ $doc['payment']['reference_type'] }})</td><td>{{ $doc['payment']['reference'] }}</td></tr>
        @endif
    </table>

    <div class="footer">{{ $labels['footer'] }}</div>
</body>
</html>
