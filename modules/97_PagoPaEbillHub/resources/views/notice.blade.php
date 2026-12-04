<!DOCTYPE html>
<html lang="{{ app()->getLocale() }}">
<head>
    <meta charset="utf-8">
    <title>{{ __('pagopa_ebill_hub.notice.title') }} {{ $notice }}</title>
    <style>
        body { font-family: DejaVu Sans, sans-serif; font-size: 10px; color: #111; }
        h1 { font-size: 16px; margin: 0 0 4px; }
        h2 { font-size: 11px; margin: 14px 0 4px; border-bottom: 1px solid #0b3b8c; color: #0b3b8c; }
        table { width: 100%; border-collapse: collapse; }
        td, th { padding: 3px 4px; vertical-align: top; text-align: left; }
        .box { border: 1px solid #0b3b8c; padding: 8px; margin-top: 8px; }
        .big { font-size: 14px; font-weight: bold; }
        .muted { color: #555; }
        .stub { border: 1px dashed #777; padding: 6px; margin-top: 8px; page-break-inside: avoid; }
        .code { font-family: DejaVu Sans Mono, monospace; letter-spacing: 1px; }
        img.qr { width: 110px; height: 110px; }
        img.bar { height: 40px; width: 100%; }
    </style>
</head>
<body>
<h1>{{ __('pagopa_ebill_hub.notice.title') }}</h1>
<div class="muted">{{ __('pagopa_ebill_hub.notice.subtitle') }}</div>

<table style="margin-top: 8px;">
    <tr>
        <td style="width: 50%;">
            <strong>{{ __('pagopa_ebill_hub.notice.creditor') }}</strong><br>
            {{ $config->creditor_name }}<br>
            {{ __('pagopa_ebill_hub.notice.fiscal_code') }}: {{ $config->creditor_fiscal_code }}
        </td>
        <td>
            <strong>{{ __('pagopa_ebill_hub.notice.debtor') }}</strong><br>
            {{ $position->debtor_full_name }}<br>
            @if ($position->debtor_fiscal_code)
                {{ __('pagopa_ebill_hub.notice.fiscal_code') }}: {{ $position->debtor_fiscal_code }}
            @endif
        </td>
    </tr>
</table>

<div class="box">
    <table>
        <tr>
            <td>{{ __('pagopa_ebill_hub.notice.causale') }}</td>
            <td><strong>{{ $position->causale }}</strong></td>
        </tr>
        <tr>
            <td>{{ __('pagopa_ebill_hub.notice.amount') }}</td>
            <td class="big">&euro; {{ $amount }}</td>
        </tr>
        <tr>
            <td>{{ __('pagopa_ebill_hub.notice.due_date') }}</td>
            <td><strong>{{ $dueDate }}</strong></td>
        </tr>
        <tr>
            <td>{{ __('pagopa_ebill_hub.notice.notice_number') }}</td>
            <td class="code big">{{ $notice }}</td>
        </tr>
        @if ($position->cbill_code)
            <tr>
                <td>{{ __('pagopa_ebill_hub.notice.cbill') }}</td>
                <td class="code"><strong>{{ $position->cbill_code }}</strong></td>
            </tr>
        @endif
    </table>
</div>

<h2>{{ $isPlan ? __('pagopa_ebill_hub.notice.installments') : __('pagopa_ebill_hub.notice.single_payment') }}</h2>
@foreach ($stubs as $stub)
    <div class="stub">
        <table>
            <tr>
                <td style="width: 125px;"><img class="qr" src="{{ $stub['qr'] }}" alt="QR"></td>
                <td>
                    @if ($stub['number'] !== null)
                        <strong>{{ __('pagopa_ebill_hub.notice.installment', ['number' => $stub['number']]) }}</strong><br>
                    @endif
                    {{ __('pagopa_ebill_hub.notice.notice_number') }}: <span class="code">{{ $stub['notice'] }}</span><br>
                    {{ __('pagopa_ebill_hub.notice.amount') }}: <strong>&euro; {{ $stub['amount'] }}</strong><br>
                    {{ __('pagopa_ebill_hub.notice.due_date') }}: {{ $stub['due_date'] }}
                </td>
            </tr>
        </table>
        <img class="bar" src="{{ $stub['barcode'] }}" alt="{{ $stub['codeline'] }}">
        <div class="code muted" style="font-size: 8px;">{{ $stub['codeline'] }}</div>
    </div>
@endforeach

<h2>{{ __('pagopa_ebill_hub.notice.how_to_pay') }}</h2>
<ul>
    <li>{{ __('pagopa_ebill_hub.notice.channel_app') }}</li>
    <li>{{ __('pagopa_ebill_hub.notice.channel_branch') }}</li>
    <li>{{ __('pagopa_ebill_hub.notice.channel_online') }}</li>
    @if ($position->cbill_code)
        <li>{{ __('pagopa_ebill_hub.notice.channel_cbill', ['code' => $position->cbill_code]) }}</li>
    @endif
</ul>
<div class="muted">{{ __('pagopa_ebill_hub.notice.footer') }}</div>
</body>
</html>
