@extends('payroll::layout')

@section('title', $t['XBORDER_PDF.STMT_TITLE'] ?? 'XBORDER_PDF.STMT_TITLE')

@section('content')
    <h1>{{ $t['XBORDER_PDF.STMT_TITLE'] ?? 'XBORDER_PDF.STMT_TITLE' }} {{ $data['year'] }}</h1>
    <p><strong>{{ $data['employee_name'] }}</strong></p>

    @unless ($data['applicable'])
        <p class="muted">{{ $t['XBORDER_PDF.STMT_NOT_APPLICABLE'] ?? 'XBORDER_PDF.STMT_NOT_APPLICABLE' }}</p>
    @endunless

    <table>
        <tr><td>{{ $t['XBORDER_PDF.STMT_RATE'] ?? 'XBORDER_PDF.STMT_RATE' }}</td><td class="right">{{ $data['exchange_rate'] }}</td></tr>
        <tr><td>{{ $t['XBORDER_PDF.STMT_GROSS_CHF'] ?? 'XBORDER_PDF.STMT_GROSS_CHF' }}</td><td class="right">CHF {{ $data['income']['gross_chf'] }}</td></tr>
        <tr><td>{{ $t['XBORDER_PDF.STMT_GROSS_EUR'] ?? 'XBORDER_PDF.STMT_GROSS_EUR' }}</td><td class="right">EUR {{ $data['income']['gross_eur'] }}</td></tr>
        <tr><td>{{ $t['XBORDER_PDF.STMT_SOCIAL'] ?? 'XBORDER_PDF.STMT_SOCIAL' }}</td><td class="right">EUR {{ $data['income']['social_eur'] }}</td></tr>
        <tr><td>{{ $t['XBORDER_PDF.STMT_FRANCHIGIA'] ?? 'XBORDER_PDF.STMT_FRANCHIGIA' }}</td><td class="right">EUR {{ $data['franchigia_eur'] }}</td></tr>
        <tr class="total"><td>{{ $t['XBORDER_PDF.STMT_BASE'] ?? 'XBORDER_PDF.STMT_BASE' }}</td><td class="right">EUR {{ $data['taxable_base_eur'] }}</td></tr>
    </table>

    <h2>{{ $t['XBORDER_PDF.STMT_BRACKETS'] ?? 'XBORDER_PDF.STMT_BRACKETS' }}</h2>
    <table>
        @foreach ($data['irpef']['brackets'] as $bracket)
            <tr>
                <td>{{ $bracket['from'] }} - {{ $bracket['to'] ?? '∞' }}</td>
                <td class="right">{{ $bracket['rate_percent'] }} %</td>
                <td class="right">EUR {{ $bracket['amount_eur'] }}</td>
            </tr>
        @endforeach
        <tr class="total"><td colspan="2">{{ $t['XBORDER_PDF.STMT_IRPEF'] ?? 'XBORDER_PDF.STMT_IRPEF' }}</td><td class="right">EUR {{ $data['irpef']['gross_due_eur'] }}</td></tr>
    </table>

    <h2>{{ $t['XBORDER_PDF.STMT_CREDIT_TITLE'] ?? 'XBORDER_PDF.STMT_CREDIT_TITLE' }}</h2>
    <table>
        <tr><td>{{ $t['XBORDER_PDF.STMT_SWISS_PAID'] ?? 'XBORDER_PDF.STMT_SWISS_PAID' }}</td><td class="right">CHF {{ $data['swiss_tax']['paid_chf'] }} / EUR {{ $data['swiss_tax']['paid_eur'] }}</td></tr>
        <tr><td>{{ $t['XBORDER_PDF.STMT_CREDIT'] ?? 'XBORDER_PDF.STMT_CREDIT' }}</td><td class="right">EUR {{ $data['credit_art165_eur'] }}</td></tr>
        <tr><td>{{ $t['XBORDER_PDF.STMT_EXCESS'] ?? 'XBORDER_PDF.STMT_EXCESS' }}</td><td class="right">EUR {{ $data['excess_credit_eur'] }}</td></tr>
        <tr class="total"><td>{{ $t['XBORDER_PDF.STMT_RESIDUAL'] ?? 'XBORDER_PDF.STMT_RESIDUAL' }}</td><td class="right">EUR {{ $data['residual_irpef_eur'] }}</td></tr>
    </table>
@endsection
