@extends('payroll::layout')

@section('title', $t['XBORDER_PDF.CERT_TITLE'] ?? 'XBORDER_PDF.CERT_TITLE')

@section('content')
    <table class="parties">
        <tr>
            <td>
                <strong>{{ $t['XBORDER_PDF.CERT_EMPLOYER'] ?? 'XBORDER_PDF.CERT_EMPLOYER' }}</strong><br>
                {{ $data['employer']['name'] }}<br>
                {{ $data['employer']['uid'] }}
            </td>
            <td>
                <strong>{{ $t['XBORDER_PDF.CERT_EMPLOYEE'] ?? 'XBORDER_PDF.CERT_EMPLOYEE' }}</strong><br>
                {{ $data['employee']['name'] }}<br>
                {{ $t['XBORDER_PDF.CERT_BIRTH_DATE'] ?? 'XBORDER_PDF.CERT_BIRTH_DATE' }}: {{ $data['employee']['birth_date'] }}<br>
                {{ $t['XBORDER_PDF.CERT_PERMIT'] ?? 'XBORDER_PDF.CERT_PERMIT' }}: {{ $data['employee']['permit_type'] }}
            </td>
        </tr>
    </table>

    <h1>{{ $t['XBORDER_PDF.CERT_TITLE'] ?? 'XBORDER_PDF.CERT_TITLE' }} {{ $data['year'] }}</h1>
    <p class="muted">{{ $t['XBORDER_PDF.CERT_PERIOD'] ?? 'XBORDER_PDF.CERT_PERIOD' }}: {{ $data['period']['from'] }} - {{ $data['period']['to'] }}</p>

    <table>
        <tr><td>{{ $t['XBORDER_PDF.CERT_GROSS'] ?? 'XBORDER_PDF.CERT_GROSS' }}</td><td class="right">CHF {{ $data['boxes']['gross_chf'] }}</td></tr>
        <tr><td>{{ $t['XBORDER_PDF.CERT_SOCIAL'] ?? 'XBORDER_PDF.CERT_SOCIAL' }}</td><td class="right">CHF {{ $data['boxes']['social_chf'] }}</td></tr>
        <tr><td>{{ $t['XBORDER_PDF.CERT_TAX'] ?? 'XBORDER_PDF.CERT_TAX' }}</td><td class="right">CHF {{ $data['boxes']['withholding_tax_chf'] }}</td></tr>
        <tr class="total"><td>{{ $t['XBORDER_PDF.CERT_NET'] ?? 'XBORDER_PDF.CERT_NET' }}</td><td class="right">CHF {{ $data['boxes']['net_chf'] }}</td></tr>
    </table>

    <h2>{{ $t['XBORDER_PDF.CERT_BOX15'] ?? 'XBORDER_PDF.CERT_BOX15' }}</h2>
    <ul>
        @foreach ($remarks as $remark)
            <li>{{ $remark }}</li>
        @endforeach
    </ul>
@endsection
