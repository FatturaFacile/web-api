<!DOCTYPE html>
<html>
<head>
    <meta charset="UTF-8">
    <title>{{ __('association_nonprofit.notice.title') }} {{ $campaign->fiscal_year }}</title>
    <style>
        body { font-family: DejaVu Sans, sans-serif; font-size: 12px; color: #1f2933; }
        h1 { font-size: 16px; }
        table { width: 100%; border-collapse: collapse; margin-top: 6mm; }
        td { padding: 2mm; border-bottom: 1px solid #cbd2d9; }
        td.label { width: 40%; color: #616e7c; }
        .page { page-break-after: always; }
        .page:last-child { page-break-after: auto; }
    </style>
</head>
<body>
    @php($currency = $tenant?->default_currency ?: 'EUR')
    @foreach ($notices as $notice)
        <div class="page">
            <strong>{{ $tenant?->legal_name ?: $tenant?->name }}</strong>
            <h1>{{ __('association_nonprofit.notice.title') }} {{ $campaign->fiscal_year }}</h1>
            <p>{{ $campaign->campaign_name }}</p>
            <table>
                <tr><td class="label">{{ __('association_nonprofit.notice.member') }}</td><td>{{ $notice['name'] }}</td></tr>
                <tr><td class="label">{{ __('association_nonprofit.notice.amount') }}</td><td>{{ number_format((float) $notice['amount'], 2, ',', '.') }} {{ $currency }}</td></tr>
                @if ((float) $notice['discount'] > 0)
                    <tr><td class="label">{{ __('association_nonprofit.notice.discount') }}</td><td>{{ number_format((float) $notice['discount'], 2, ',', '.') }} {{ $currency }}</td></tr>
                @endif
                <tr><td class="label">{{ __('association_nonprofit.notice.due') }}</td><td>{{ \Carbon\CarbonImmutable::parse($notice['due_on'])->format('d/m/Y') }}</td></tr>
            </table>
            <p>{{ __('association_nonprofit.notice.channel.'.$campaign->payment_channel->value) }}</p>
        </div>
    @endforeach
</body>
</html>
