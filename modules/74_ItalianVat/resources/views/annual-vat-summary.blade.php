<!DOCTYPE html>
<html lang="{{ app()->getLocale() }}">
<head>
    <meta charset="utf-8">
    <title>{{ __('italian_vat.annual_export.title', ['year' => $summary['year']]) }}</title>
    <style>
        body { font-family: DejaVu Sans, sans-serif; font-size: 10px; color: #111; }
        h1 { font-size: 15px; margin-bottom: 4px; }
        h2 { font-size: 11px; margin: 12px 0 4px; border-bottom: 1px solid #999; }
        table { width: 100%; border-collapse: collapse; }
        th, td { padding: 3px 4px; border: 1px solid #bbb; }
        th { background: #f3f3f3; text-align: left; }
        td.label { width: 55%; background: #f3f3f3; }
        td.amount, th.amount { text-align: right; }
        .note { margin-top: 12px; color: #555; }
    </style>
</head>
<body>
<h1>{{ __('italian_vat.annual_export.title', ['year' => $summary['year']]) }}</h1>

<h2>{{ __('italian_vat.annual_export.taxpayer') }}</h2>
<table>
    <tr><td class="label">{{ __('italian_vat.annual_export.name') }}</td><td>{{ $summary['taxpayer']['name'] }}</td></tr>
    <tr><td class="label">{{ __('italian_vat.annual_export.vat_number') }}</td><td>{{ $summary['taxpayer']['vat_number'] }}</td></tr>
    <tr><td class="label">{{ __('italian_vat.annual_export.fiscal_code') }}</td><td>{{ $summary['taxpayer']['fiscal_code'] }}</td></tr>
    <tr><td class="label">{{ __('italian_vat.annual_export.status') }}</td><td>{{ $summary['status'] }}</td></tr>
    <tr><td class="label">{{ __('italian_vat.annual_export.reconciled') }}</td><td>{{ $summary['is_reconciled'] ? __('italian_vat.annual_export.yes') : __('italian_vat.annual_export.no') }}</td></tr>
</table>

@foreach (['sales', 'purchases', 'receipts'] as $register)
    <h2>{{ __('italian_vat.annual_export.register_'.$register) }}</h2>
    <table>
        <tr>
            <th>{{ __('italian_vat.annual_export.rate') }}</th>
            <th>{{ __('italian_vat.annual_export.nature') }}</th>
            <th class="amount">{{ __('italian_vat.annual_export.taxable') }}</th>
            <th class="amount">{{ __('italian_vat.annual_export.vat') }}</th>
            <th class="amount">{{ __('italian_vat.annual_export.deductible_vat') }}</th>
        </tr>
        @foreach ($summary['registers'][$register]['rows'] as $row)
            <tr>
                <td>{{ $row['rate'] }}</td>
                <td>{{ $row['nature'] }}</td>
                <td class="amount">{{ number_format((float) $row['taxable'], 2, ',', '.') }}</td>
                <td class="amount">{{ number_format((float) $row['vat'], 2, ',', '.') }}</td>
                <td class="amount">{{ number_format((float) $row['deductible_vat'], 2, ',', '.') }}</td>
            </tr>
        @endforeach
        <tr>
            <th colspan="2">{{ __('italian_vat.annual_export.totals') }}</th>
            <th class="amount">{{ number_format((float) $summary['registers'][$register]['totals']['taxable'], 2, ',', '.') }}</th>
            <th class="amount">{{ number_format((float) $summary['registers'][$register]['totals']['vat'], 2, ',', '.') }}</th>
            <th class="amount">{{ number_format((float) $summary['registers'][$register]['totals']['deductible_vat'], 2, ',', '.') }}</th>
        </tr>
    </table>
@endforeach

<h2>{{ __('italian_vat.annual_export.result') }}</h2>
<table>
    @foreach (['total_output_vat', 'total_input_vat', 'pro_rata_percentage', 'pro_rata_adjustment', 'prior_year_credit', 'interest_total', 'paid_total', 'annual_debit', 'annual_credit'] as $field)
        <tr><td class="label">{{ __('italian_vat.annual_export.'.$field) }}</td><td class="amount">{{ number_format((float) $summary['result'][$field], 2, ',', '.') }}</td></tr>
    @endforeach
</table>

<p class="note">{{ __('italian_vat.annual_export.note') }}</p>
</body>
</html>
