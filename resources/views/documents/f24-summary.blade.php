<!DOCTYPE html>
<html lang="{{ str_replace('_', '-', app()->getLocale()) }}">
<head>
    <meta charset="utf-8">
    <title>{{ __('f24_pdf.title') }} {{ $delegation->payment_date->toDateString() }}</title>
    <style>
        @page { margin: 22mm 16mm 20mm 16mm; }
        body { font-family: 'DejaVu Sans', sans-serif; font-size: 10px; color: #1f2933; }
        h1 { font-size: 17px; margin: 0 0 4px 0; }
        h2 { font-size: 11px; margin: 16px 0 4px 0; text-transform: uppercase; color: #52606d; }
        table { width: 100%; border-collapse: collapse; }
        th { text-align: left; background: #f0f4f8; border-bottom: 1px solid #9fb3c8; padding: 5px 6px; }
        td { padding: 5px 6px; border-bottom: 1px solid #e4e7eb; vertical-align: top; }
        .right { text-align: right; }
        .muted { color: #7b8794; }
        .notice { border: 1px solid #e0b100; background: #fff8e1; padding: 8px; margin: 12px 0; }
        .totals td { border: 0; padding: 3px 6px; }
        .totals .grand td { border-top: 1px solid #1f2933; font-weight: bold; font-size: 11px; }
    </style>
</head>
<body>
    <h1>{{ __('f24_pdf.title') }}</h1>
    <div class="muted">{{ $tenant?->legal_name ?: $tenant?->name }}</div>

    <div class="notice">{{ __('f24_pdf.notice') }}</div>

    <h2>{{ __('f24_pdf.taxpayer') }}</h2>
    <table role="presentation">
        <tr><td style="width: 30%">{{ __('f24_pdf.fiscal_code') }}</td><td><strong>{{ $delegation->taxpayer_fiscal_code }}</strong></td></tr>
        <tr><td>{{ __('f24_pdf.name') }}</td><td>{{ trim($delegation->taxpayer_name.' '.$delegation->taxpayer_first_name) }}</td></tr>
        <tr><td>{{ __('f24_pdf.payment_date') }}</td><td>{{ $delegation->payment_date->toDateString() }}</td></tr>
        <tr><td>{{ __('f24_pdf.status') }}</td><td>{{ __('f24_pdf.statuses.'.$delegation->status) }}</td></tr>
    </table>

    @foreach ($sections as $section => $data)
        <h2>{{ __('f24_pdf.sections.'.$section) }}</h2>
        <table>
            <thead>
                <tr>
                    <th>{{ __('f24_pdf.tax_code') }}</th>
                    <th>{{ __('f24_pdf.institution') }}</th>
                    <th>{{ __('f24_pdf.reference') }}</th>
                    <th>{{ __('f24_pdf.period') }}</th>
                    <th class="right">{{ __('f24_pdf.debit') }}</th>
                    <th class="right">{{ __('f24_pdf.credit') }}</th>
                </tr>
            </thead>
            <tbody>
                @foreach ($data['lines'] as $line)
                    <tr>
                        <td>{{ $line['tax_code'] }}</td>
                        <td>{{ $line['institution_code'] }}</td>
                        <td>{{ $line['reference_number'] }} {{ $line['installment'] }}</td>
                        <td>{{ trim(($line['reference_period'] ?? '').' '.($line['reference_year'] ?? '')) }}</td>
                        <td class="right">{{ number_format((float) $line['debit_amount'], 2, '.', "'") }}</td>
                        <td class="right">{{ number_format((float) $line['credit_amount'], 2, '.', "'") }}</td>
                    </tr>
                @endforeach
                <tr>
                    <td colspan="4" class="right muted">{{ __('f24_pdf.section_total') }}</td>
                    <td class="right"><strong>{{ number_format((float) $data['debit'], 2, '.', "'") }}</strong></td>
                    <td class="right"><strong>{{ number_format((float) $data['credit'], 2, '.', "'") }}</strong></td>
                </tr>
            </tbody>
        </table>
    @endforeach

    <table class="totals" style="width: 45%; margin-left: 55%; margin-top: 14px" role="presentation">
        <tr><td>{{ __('f24_pdf.total_debit') }}</td><td class="right">{{ number_format((float) $delegation->total_debit, 2, '.', "'") }}</td></tr>
        <tr><td>{{ __('f24_pdf.total_credit') }}</td><td class="right">{{ number_format((float) $delegation->total_credit, 2, '.', "'") }}</td></tr>
        <tr class="grand"><td>{{ __('f24_pdf.total_payable') }}</td><td class="right">EUR {{ number_format((float) $delegation->total_payable, 2, '.', "'") }}</td></tr>
    </table>
</body>
</html>
