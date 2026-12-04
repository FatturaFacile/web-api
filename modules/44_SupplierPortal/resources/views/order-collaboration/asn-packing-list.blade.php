<!DOCTYPE html>
<html lang="{{ app()->getLocale() }}">
<head>
    <meta charset="utf-8">
    <title>{{ __('supplier_orders.asn_documents.packing_list') }} {{ $asn->asn_number }}</title>
    <style>
        body { font-family: DejaVu Sans, sans-serif; font-size: 10px; color: #111; }
        h1 { font-size: 16px; margin: 0 0 8px; }
        h2 { font-size: 12px; margin: 16px 0 4px; }
        table { width: 100%; border-collapse: collapse; margin-bottom: 6px; }
        th, td { border: 1px solid #999; padding: 3px 5px; text-align: left; }
        th { background: #eee; }
        .num { text-align: right; }
        .meta td { border: none; padding: 1px 4px 1px 0; }
    </style>
</head>
<body>
    <h1>{{ __('supplier_orders.asn_documents.packing_list') }} - {{ $asn->asn_number }}</h1>
    <table class="meta">
        <tr><td>{{ __('supplier_orders.asn_documents.supplier') }}</td><td>{{ $supplierName }}</td><td>{{ __('supplier_orders.asn_documents.buyer') }}</td><td>{{ $buyer }}</td></tr>
        <tr><td>{{ __('supplier_orders.asn_documents.order') }}</td><td>{{ $orderNumber }}</td><td>{{ __('supplier_orders.asn_documents.delivery_note') }}</td><td>{{ $asn->supplier_ddt_number }}</td></tr>
        <tr><td>{{ __('supplier_orders.asn_documents.ship_date') }}</td><td>{{ $asn->ship_date?->format('Y-m-d') }}</td><td>{{ __('supplier_orders.asn_documents.expected_arrival') }}</td><td>{{ $asn->expected_arrival_date?->format('Y-m-d') }}</td></tr>
        <tr><td>{{ __('supplier_orders.asn_documents.carrier') }}</td><td>{{ $asn->carrier_name }}</td><td>{{ __('supplier_orders.asn_documents.tracking') }}</td><td>{{ $asn->tracking_number }}</td></tr>
        <tr><td>{{ __('supplier_orders.asn_documents.packages') }}</td><td>{{ $asn->packages_count }}</td><td>{{ __('supplier_orders.asn_documents.gross_weight') }}</td><td>{{ $asn->gross_weight_kg }}</td></tr>
    </table>

    <h2>{{ __('supplier_orders.asn_documents.lines') }}</h2>
    <table>
        <thead>
            <tr>
                <th>#</th><th>{{ __('supplier_orders.asn_documents.sku') }}</th><th>{{ __('supplier_orders.asn_documents.description') }}</th>
                <th class="num">{{ __('supplier_orders.asn_documents.quantity') }}</th><th>{{ __('supplier_orders.asn_documents.uom') }}</th>
                <th>{{ __('supplier_orders.asn_documents.lot') }}</th><th>{{ __('supplier_orders.asn_documents.expiry') }}</th>
            </tr>
        </thead>
        <tbody>
            @foreach ($lines as $line)
                <tr>
                    <td>{{ $line->line_number }}</td><td>{{ $line->item_sku }}</td><td>{{ $line->description }}</td>
                    <td class="num">{{ $line->quantity_shipped }}</td><td>{{ $line->uom }}</td>
                    <td>{{ $line->supplier_lot_number }}</td><td>{{ $line->lot_expiry_date?->format('Y-m-d') }}</td>
                </tr>
            @endforeach
        </tbody>
    </table>

    @foreach ($units as $unit)
        <h2>{{ __('supplier_orders.asn_documents.unit') }} {{ $unit['sscc'] }} - {{ $unit['type'] }}@if ($unit['weight']) ({{ $unit['weight'] }} kg)@endif</h2>
        <table>
            <thead>
                <tr><th>#</th><th>{{ __('supplier_orders.asn_documents.sku') }}</th><th>{{ __('supplier_orders.asn_documents.description') }}</th><th class="num">{{ __('supplier_orders.asn_documents.quantity') }}</th><th>{{ __('supplier_orders.asn_documents.uom') }}</th></tr>
            </thead>
            <tbody>
                @foreach ($unit['lines'] as $packed)
                    <tr><td>{{ $packed['line'] }}</td><td>{{ $packed['sku'] }}</td><td>{{ $packed['description'] }}</td><td class="num">{{ $packed['quantity'] }}</td><td>{{ $packed['uom'] }}</td></tr>
                @endforeach
            </tbody>
        </table>
    @endforeach
</body>
</html>
