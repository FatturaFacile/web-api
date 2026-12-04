<!DOCTYPE html>
<html lang="{{ $locale }}">
<head>
    <meta charset="utf-8">
    <title>{{ __('workshop_tire_shop.receipt.title', [], $locale) }} {{ $deposit->deposit_code }}</title>
    <style>
        body { font-family: Arial, Helvetica, sans-serif; font-size: 13px; color: #1f2937; margin: 24px; }
        h1 { font-size: 20px; margin: 0 0 4px; }
        h2 { font-size: 14px; margin: 18px 0 6px; border-bottom: 1px solid #d1d5db; padding-bottom: 3px; }
        table { border-collapse: collapse; width: 100%; }
        td, th { text-align: left; padding: 3px 6px; vertical-align: top; }
        th { width: 38%; font-weight: normal; color: #6b7280; }
        .tread td { text-align: center; border: 1px solid #d1d5db; }
        .warning { color: #b45309; }
        .danger { color: #b91c1c; font-weight: bold; }
        .sign { margin-top: 36px; border-top: 1px solid #6b7280; width: 260px; padding-top: 4px; color: #6b7280; }
    </style>
</head>
<body>
    <h1>{{ __('workshop_tire_shop.receipt.title', [], $locale) }}</h1>
    <div>{{ $company }}</div>

    <h2>{{ __('workshop_tire_shop.receipt.deposit', [], $locale) }}</h2>
    <table>
        <tr><th>{{ __('workshop_tire_shop.receipt.code', [], $locale) }}</th><td>{{ $deposit->deposit_code }}</td></tr>
        <tr><th>{{ __('workshop_tire_shop.receipt.date', [], $locale) }}</th><td>{{ $issuedAt }}</td></tr>
        <tr><th>{{ __('workshop_tire_shop.receipt.customer', [], $locale) }}</th><td>{{ $customerName }}</td></tr>
        <tr><th>{{ __('workshop_tire_shop.receipt.vehicle', [], $locale) }}</th><td>{{ $vehicle?->license_plate }} {{ trim(($vehicle?->make ?? '').' '.($vehicle?->model ?? '')) }}</td></tr>
        <tr><th>{{ __('workshop_tire_shop.receipt.location', [], $locale) }}</th><td>{{ $deposit->bin_barcode ?? '-' }}</td></tr>
    </table>

    <h2>{{ __('workshop_tire_shop.receipt.tires', [], $locale) }}</h2>
    <table>
        <tr><th>{{ __('workshop_tire_shop.receipt.season', [], $locale) }}</th><td>{{ $seasonLabel }}</td></tr>
        <tr><th>{{ __('workshop_tire_shop.receipt.brand', [], $locale) }}</th><td>{{ trim(($deposit->tire_brand ?? '').' '.($deposit->tire_model ?? '')) }}</td></tr>
        <tr><th>{{ __('workshop_tire_shop.receipt.size', [], $locale) }}</th><td>{{ $deposit->tire_size }}</td></tr>
        <tr><th>{{ __('workshop_tire_shop.receipt.dot', [], $locale) }}</th><td>{{ $deposit->dot_code ?? '-' }}</td></tr>
        <tr><th>{{ __('workshop_tire_shop.receipt.rims', [], $locale) }}</th><td>{{ $deposit->with_rims ? $rimLabel : __('workshop_tire_shop.receipt.no_rims', [], $locale) }}</td></tr>
        @if ($deposit->rim_condition_notes)
            <tr><th>{{ __('workshop_tire_shop.receipt.rim_notes', [], $locale) }}</th><td>{{ $deposit->rim_condition_notes }}</td></tr>
        @endif
    </table>

    <h2>{{ __('workshop_tire_shop.receipt.tread', [], $locale) }}</h2>
    <table class="tread">
        <tr>@foreach ($treads as $tread)<th>{{ $tread['code'] }}</th>@endforeach</tr>
        <tr>@foreach ($treads as $tread)<td>{{ $tread['depth'] !== null ? $tread['depth'].' mm' : '-' }}</td>@endforeach</tr>
    </table>

    @if (count($warnings) > 0)
        <h2>{{ __('workshop_tire_shop.receipt.warnings', [], $locale) }}</h2>
        <ul>
            @foreach ($warnings as $warning)
                <li class="{{ $warning['severity'] === 'danger' ? 'danger' : 'warning' }}">{{ $warning['message'] }}</li>
            @endforeach
        </ul>
    @endif

    @if ($tariff)
        <h2>{{ __('workshop_tire_shop.receipt.fee', [], $locale) }}</h2>
        <div>{{ __('workshop_tire_shop.receipt.fee_line', ['amount' => number_format((float) $tariff->fee_amount, 2, '.', "'"), 'currency' => $tariff->currency, 'months' => $tariff->per_months], $locale) }}</div>
    @endif

    <h2>{{ __('workshop_tire_shop.receipt.terms_title', [], $locale) }}</h2>
    <div>{{ __('workshop_tire_shop.receipt.terms', [], $locale) }}</div>

    <div class="sign">{{ __('workshop_tire_shop.receipt.signature', [], $locale) }}</div>
</body>
</html>
