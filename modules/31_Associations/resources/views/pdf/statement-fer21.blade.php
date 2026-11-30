<!DOCTYPE html>
<html>
<head>
    <meta charset="UTF-8">
    <title>{{ __('association_nonprofit.fer.title') }} {{ $statement['year'] }}</title>
    <style>
        body { font-family: DejaVu Sans, sans-serif; font-size: 11px; color: #1f2933; }
        h1 { font-size: 16px; }
        h2 { font-size: 13px; margin-top: 8mm; }
        table { width: 100%; border-collapse: collapse; margin-top: 2mm; }
        td, th { padding: 1.5mm 2mm; border-bottom: 1px solid #cbd2d9; text-align: left; }
        .amount, th.amount { text-align: right; }
        .total td { font-weight: bold; }
        .check { margin-top: 6mm; font-size: 9px; color: #616e7c; }
    </style>
</head>
<body>
    @php
        $c = $statement['currency'];
        $money = static fn ($value): string => number_format((float) $value, 2, '.', "'");
    @endphp
    <strong>{{ $tenant?->legal_name ?: $tenant?->name }}</strong>
    <h1>{{ __('association_nonprofit.fer.title') }} {{ $statement['year'] }} ({{ $c }})</h1>

    <h2>{{ __('association_nonprofit.fer.balance_sheet') }}</h2>
    @php($bs = $statement['balance_sheet'])
    <table>
        <tr><th colspan="2">{{ __('association_nonprofit.fer.assets') }}</th></tr>
        <tr><td>{{ __('association_nonprofit.fer.current_assets') }}</td><td class="amount">{{ $money($bs['assets']['current_assets']) }}</td></tr>
        <tr><td>{{ __('association_nonprofit.fer.fixed_assets') }}</td><td class="amount">{{ $money($bs['assets']['fixed_assets']) }}</td></tr>
        <tr class="total"><td>{{ __('association_nonprofit.fer.total_assets') }}</td><td class="amount">{{ $money($bs['assets']['total']) }}</td></tr>
        <tr><th colspan="2">{{ __('association_nonprofit.fer.liabilities') }}</th></tr>
        <tr><td>{{ __('association_nonprofit.fer.borrowed_capital') }}</td><td class="amount">{{ $money($bs['liabilities']['borrowed_capital']) }}</td></tr>
        <tr><td>{{ __('association_nonprofit.fer.restricted_funds') }}</td><td class="amount">{{ $money($bs['liabilities']['restricted_funds']) }}</td></tr>
        <tr><td>{{ __('association_nonprofit.fer.organisation_capital') }}</td><td class="amount">{{ $money($bs['liabilities']['organisation_capital']) }}</td></tr>
        <tr class="total"><td>{{ __('association_nonprofit.fer.total_liabilities') }}</td><td class="amount">{{ $money($bs['liabilities']['total']) }}</td></tr>
    </table>

    <h2>{{ __('association_nonprofit.fer.operating') }}</h2>
    @php($op = $statement['operating_statement'])
    <table>
        <tr><td>{{ __('association_nonprofit.fer.revenues') }}</td><td class="amount">{{ $money($op['revenues']) }}</td></tr>
        <tr><td>{{ __('association_nonprofit.fer.costs') }}</td><td class="amount">{{ $money($op['costs']) }}</td></tr>
        <tr class="total"><td>{{ __('association_nonprofit.fer.operating_result') }}</td><td class="amount">{{ $money($op['operating_result']) }}</td></tr>
        <tr><td>{{ __('association_nonprofit.fer.fund_change') }}</td><td class="amount">{{ $money($op['fund_change']) }}</td></tr>
        <tr class="total"><td>{{ __('association_nonprofit.fer.annual_result') }}</td><td class="amount">{{ $money($op['annual_result']) }}</td></tr>
    </table>

    <h2>{{ __('association_nonprofit.fer.capital_changes') }}</h2>
    <table>
        <tr>
            <th>{{ __('association_nonprofit.fer.fund') }}</th>
            <th class="amount">{{ __('association_nonprofit.fer.opening') }}</th>
            <th class="amount">{{ __('association_nonprofit.fer.allocations') }}</th>
            <th class="amount">{{ __('association_nonprofit.fer.uses') }}</th>
            <th class="amount">{{ __('association_nonprofit.fer.closing') }}</th>
        </tr>
        @foreach ($statement['capital_changes']['funds'] as $fund)
            <tr>
                <td>{{ $fund['fund_id'] === null ? __('association_nonprofit.fer.free_fund') : $fund['code'].' '.$fund['name'] }}</td>
                <td class="amount">{{ $money($fund['opening']) }}</td>
                <td class="amount">{{ $money($fund['allocations']) }}</td>
                <td class="amount">{{ $money($fund['uses']) }}</td>
                <td class="amount">{{ $money($fund['closing']) }}</td>
            </tr>
        @endforeach
    </table>
    <p class="check">{{ __('association_nonprofit.fer.check_difference') }}: {{ $money($statement['checks']['ledger_restricted_vs_fund_register']) }} {{ $c }}</p>
</body>
</html>
