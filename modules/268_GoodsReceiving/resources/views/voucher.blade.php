<!DOCTYPE html>
<html lang="{{ app()->getLocale() }}">
<head>
    <meta charset="utf-8">
    <title>{{ __('goods_receiving.voucher.title') }} {{ $voucher['receipt_number'] }}</title>
    <style>
        body { font-family: DejaVu Sans, sans-serif; font-size: 10px; color: #111; }
        h1 { font-size: 16px; margin: 0 0 4px; }
        h2 { font-size: 12px; margin: 14px 0 4px; border-bottom: 1px solid #999; padding-bottom: 2px; }
        table { width: 100%; border-collapse: collapse; margin-top: 4px; }
        th, td { border: 1px solid #bbb; padding: 3px 4px; text-align: left; vertical-align: top; }
        th { background: #eee; }
        td.num, th.num { text-align: right; }
        .meta td { border: none; padding: 1px 4px; }
        .flag { font-weight: bold; color: #b45309; }
        .small { font-size: 9px; color: #555; }
    </style>
</head>
<body>
    <h1>{{ __('goods_receiving.voucher.title') }}</h1>
    <div class="small">{{ __('goods_receiving.voucher.number') }}: <strong>{{ $voucher['receipt_number'] }}</strong> · {{ __('goods_receiving.voucher.generated_at') }}: {{ $voucher['generated_at'] }}</div>

    <table class="meta">
        <tr>
            <td>{{ __('goods_receiving.voucher.supplier') }}</td>
            <td><strong>{{ trim(($voucher['supplier']['code'] ?? '').' '.($voucher['supplier']['name'] ?? '')) }}</strong></td>
            <td>{{ __('goods_receiving.voucher.purchase_order') }}</td>
            <td><strong>{{ $voucher['purchase_order_number'] }}</strong></td>
        </tr>
        <tr>
            <td>{{ __('goods_receiving.voucher.supplier_ddt') }}</td>
            <td>{{ $voucher['supplier_ddt_number'] }} {{ $voucher['supplier_ddt_date'] ? '('.$voucher['supplier_ddt_date'].')' : '' }}</td>
            <td>{{ __('goods_receiving.voucher.arrival_date') }}</td>
            <td>{{ $voucher['physical_arrival_date'] }}</td>
        </tr>
        <tr>
            <td>{{ __('goods_receiving.voucher.carrier') }}</td>
            <td>{{ $voucher['carrier_name'] }} {{ $voucher['tracking_number'] ? '· '.$voucher['tracking_number'] : '' }}</td>
            <td>{{ __('goods_receiving.voucher.warehouse') }}</td>
            <td>{{ $voucher['warehouse'] ? trim($voucher['warehouse']['code'].' '.$voucher['warehouse']['name']) : '' }}</td>
        </tr>
        <tr>
            <td>{{ __('goods_receiving.voucher.packages') }}</td>
            <td>{{ $voucher['package_count'] }}</td>
            <td>{{ __('goods_receiving.voucher.package_condition') }}</td>
            <td>{{ __('goods_receiving.package_condition.'.$voucher['package_condition']) }} {{ $voucher['package_condition_notes'] ? '— '.$voucher['package_condition_notes'] : '' }}</td>
        </tr>
    </table>

    <h2>{{ __('goods_receiving.voucher.lines') }}</h2>
    <table>
        <thead>
            <tr>
                <th>#</th>
                <th>{{ __('goods_receiving.voucher.item') }}</th>
                <th class="num">{{ __('goods_receiving.voucher.ordered') }}</th>
                <th class="num">{{ __('goods_receiving.voucher.received') }}</th>
                <th class="num">{{ __('goods_receiving.voucher.accepted') }}</th>
                <th class="num">{{ __('goods_receiving.voucher.quarantined') }}</th>
                <th class="num">{{ __('goods_receiving.voucher.rejected') }}</th>
                <th>{{ __('goods_receiving.voucher.location') }}</th>
            </tr>
        </thead>
        <tbody>
            @foreach ($voucher['lines'] as $line)
                <tr>
                    <td>{{ $line['line_number'] }}</td>
                    <td>
                        {{ $line['sku'] }} {{ $line['description'] }}
                        @if ($line['is_quarantined'])
                            <div class="flag">{{ __('goods_receiving.voucher.quarantine_flag') }}</div>
                        @endif
                        <div class="small">{{ __('goods_receiving.quality_status.'.$line['quality_status']) }} · {{ __('goods_receiving.tolerance_status.'.$line['tolerance_status']) }}</div>
                    </td>
                    <td class="num">{{ rtrim(rtrim($line['ordered_quantity'], '0'), '.') }} {{ $line['unit_of_measure'] }}</td>
                    <td class="num">{{ rtrim(rtrim($line['received_quantity'], '0'), '.') }}</td>
                    <td class="num">{{ rtrim(rtrim($line['accepted_quantity'], '0'), '.') ?: '0' }}</td>
                    <td class="num">{{ rtrim(rtrim($line['quarantined_quantity'], '0'), '.') ?: '0' }}</td>
                    <td class="num">{{ rtrim(rtrim($line['rejected_quantity'], '0'), '.') ?: '0' }}</td>
                    <td>{{ $line['destination_location'] }}</td>
                </tr>
                @foreach ($line['tracking'] as $entry)
                    <tr class="small">
                        <td></td>
                        <td colspan="7">
                            @if ($entry['lot_number']) {{ __('goods_receiving.voucher.lot') }}: {{ $entry['lot_number'] }} · @endif
                            @if ($entry['serial_number']) {{ __('goods_receiving.voucher.serial') }}: {{ $entry['serial_number'] }} · @endif
                            @if ($entry['expiration_date']) {{ __('goods_receiving.voucher.expiry') }}: {{ $entry['expiration_date'] }} · @endif
                            {{ __('goods_receiving.voucher.quantity') }}: {{ rtrim(rtrim($entry['quantity'], '0'), '.') }}
                            @if ($entry['storage_location']) · {{ __('goods_receiving.voucher.location') }}: {{ $entry['storage_location'] }} @endif
                        </td>
                    </tr>
                @endforeach
            @endforeach
        </tbody>
    </table>

    @if ($voucher['notes'])
        <h2>{{ __('goods_receiving.voucher.notes') }}</h2>
        <p>{{ $voucher['notes'] }}</p>
    @endif
</body>
</html>
