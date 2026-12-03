<!DOCTYPE html>
<html>
<head>
    <meta charset="UTF-8">
    <title>{{ __('association_nonprofit.cert.ch_title') }} {{ $certificate->certificate_number }}</title>
    <style>
        body { font-family: DejaVu Sans, sans-serif; font-size: 11px; color: #1f2933; }
        h1 { font-size: 16px; margin-bottom: 2mm; }
        table { width: 100%; border-collapse: collapse; margin-top: 5mm; }
        td, th { padding: 2mm; border-bottom: 1px solid #cbd2d9; text-align: left; }
        td.label { width: 35%; color: #616e7c; }
        td.amount, th.amount { text-align: right; }
        .total td { font-weight: bold; }
        .note { margin-top: 8mm; font-size: 9px; color: #616e7c; }
        .cancelled { color: #d64545; font-weight: bold; }
        .signature { margin-top: 22mm; border-top: 1px solid #1f2933; width: 70mm; padding-top: 1mm; font-size: 9px; }
    </style>
</head>
<body>
    @php($currency = $tenant?->default_currency ?: 'CHF')
    <strong>{{ $tenant?->legal_name ?: $tenant?->name }}</strong>
    <h1>{{ __('association_nonprofit.cert.ch_title') }}</h1>
    @if ($certificate->cancelled_at)
        <p class="cancelled">{{ __('association_nonprofit.cert.cancelled') }}</p>
    @endif
    <table>
        <tr><td class="label">{{ __('association_nonprofit.cert.number') }}</td><td>{{ $certificate->certificate_number }}</td></tr>
        <tr><td class="label">{{ __('association_nonprofit.cert.year') }}</td><td>{{ $certificate->fiscal_year }} (01.01.{{ $certificate->fiscal_year }} – 31.12.{{ $certificate->fiscal_year }})</td></tr>
        <tr><td class="label">{{ __('association_nonprofit.cert.organisation') }}</td><td>{{ $tenant?->legal_name ?: $tenant?->name }}</td></tr>
        @if ($settings->tax_exempt_reference)
            <tr><td class="label">{{ __('association_nonprofit.cert.tax_exempt_reference') }}</td><td>{{ $settings->tax_exempt_reference }}</td></tr>
        @endif
        <tr><td class="label">{{ __('association_nonprofit.cert.donor') }}</td><td>{{ $certificate->holder['name'] ?? '' }}</td></tr>
        <tr><td class="label">{{ __('association_nonprofit.cert.address') }}</td><td>{{ $certificate->holder['address'] ?? '' }}</td></tr>
    </table>
    <p>{{ __('association_nonprofit.cert.ch_statement') }}</p>
    <table>
        <tr><th>{{ __('association_nonprofit.cert.date') }}</th><th>{{ __('association_nonprofit.cert.channel') }}</th><th class="amount">{{ __('association_nonprofit.cert.amount') }} ({{ $currency }})</th></tr>
        @foreach ($donations->where('is_tax_deductible', true) as $donation)
            <tr>
                <td>{{ $donation->received_on->format('d.m.Y') }}</td>
                <td>{{ __('association_nonprofit.channel.'.($donation->payment_channel ?: 'none')) }}</td>
                <td class="amount">{{ number_format((float) $donation->amount, 2, '.', "'") }}</td>
            </tr>
        @endforeach
        <tr class="total"><td colspan="2">{{ __('association_nonprofit.cert.total_deductible') }}</td><td class="amount">{{ number_format((float) $certificate->total_deductible_amount, 2, '.', "'") }}</td></tr>
    </table>
    @if ($excluded !== [])
        <table>
            <tr><th colspan="2">{{ __('association_nonprofit.cert.excluded_title') }}</th></tr>
            @foreach ($excluded as $reason => $amount)
                <tr><td>{{ __('association_nonprofit.cert.reason.'.$reason) }}</td><td class="amount">{{ number_format((float) $amount, 2, '.', "'") }}</td></tr>
            @endforeach
            <tr class="total"><td>{{ __('association_nonprofit.cert.total_non_deductible') }}</td><td class="amount">{{ number_format((float) $certificate->total_non_deductible_amount, 2, '.', "'") }}</td></tr>
        </table>
    @endif
    <p>{{ __('association_nonprofit.cert.issued_on') }} {{ $certificate->issued_on->format('d.m.Y') }}</p>
    <div class="signature">{{ __('association_nonprofit.cert.signature') }}</div>
    <p class="note">{{ __('association_nonprofit.cert.ch_note') }}</p>
</body>
</html>
