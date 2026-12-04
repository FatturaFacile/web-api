@extends('payroll::layout')

@section('title', $t['XBORDER_PDF.ATT_TITLE'] ?? 'XBORDER_PDF.ATT_TITLE')

@section('content')
    <h1>{{ $t['XBORDER_PDF.ATT_TITLE'] ?? 'XBORDER_PDF.ATT_TITLE' }} {{ $data['year'] }}</h1>
    <p><strong>{{ $employee }}</strong></p>

    <table>
        <tr><td>{{ $t['XBORDER_PDF.ATT_DAYS_CH'] ?? 'XBORDER_PDF.ATT_DAYS_CH' }}</td><td class="right">{{ $data['days_in_switzerland'] }}</td></tr>
        <tr><td>{{ $t['XBORDER_PDF.ATT_REMOTE'] ?? 'XBORDER_PDF.ATT_REMOTE' }}</td><td class="right">{{ $data['remote_days_italy'] }}</td></tr>
        <tr><td>{{ $t['XBORDER_PDF.ATT_TRAVEL'] ?? 'XBORDER_PDF.ATT_TRAVEL' }}</td><td class="right">{{ $data['business_travel_days'] }}</td></tr>
        <tr><td>{{ $t['XBORDER_PDF.ATT_LEAVE'] ?? 'XBORDER_PDF.ATT_LEAVE' }}</td><td class="right">{{ $data['leave_days'] }}</td></tr>
        <tr><td>{{ $t['XBORDER_PDF.ATT_DAILY_RETURN'] ?? 'XBORDER_PDF.ATT_DAILY_RETURN' }}</td><td class="right">{{ $data['daily_return_days'] }}</td></tr>
        <tr><td>{{ $t['XBORDER_PDF.ATT_NIGHTS'] ?? 'XBORDER_PDF.ATT_NIGHTS' }}</td><td class="right">{{ $data['nights_away'] }}</td></tr>
        <tr class="total">
            <td>{{ $t['XBORDER_PDF.ATT_COMPLIANT'] ?? 'XBORDER_PDF.ATT_COMPLIANT' }}</td>
            <td class="right">{{ $data['daily_return_compliant'] ? ($t['XBORDER_PDF.YES'] ?? 'XBORDER_PDF.YES') : ($t['XBORDER_PDF.NO'] ?? 'XBORDER_PDF.NO') }}</td>
        </tr>
    </table>
@endsection
