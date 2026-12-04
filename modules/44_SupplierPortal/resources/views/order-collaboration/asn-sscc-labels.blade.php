<!DOCTYPE html>
<html lang="{{ app()->getLocale() }}">
<head>
    <meta charset="utf-8">
    <title>{{ __('supplier_orders.asn_documents.sscc_labels') }} {{ $asn->asn_number }}</title>
    <style>
        @page { margin: 12mm; }
        body { font-family: DejaVu Sans, sans-serif; font-size: 10px; color: #000; }
        .label { border: 1px solid #000; padding: 8mm; height: 118mm; page-break-after: always; }
        .row { margin-bottom: 3mm; }
        .big { font-size: 15px; font-weight: bold; }
        .barcode { text-align: center; margin-top: 8mm; }
        .barcode img { width: 150mm; height: 28mm; }
        .readable { text-align: center; font-size: 14px; letter-spacing: 1px; margin-top: 2mm; }
    </style>
</head>
<body>
    @foreach ($labels as $label)
        <div class="label">
            <div class="row"><strong>{{ __('supplier_orders.asn_documents.from') }}</strong> {{ $supplierName }}</div>
            <div class="row"><strong>{{ __('supplier_orders.asn_documents.to') }}</strong> {{ $buyer }}</div>
            <div class="row"><strong>{{ __('supplier_orders.asn_documents.order') }}</strong> {{ $orderNumber }} &nbsp; <strong>{{ __('supplier_orders.asn_documents.delivery_note') }}</strong> {{ $asn->supplier_ddt_number }}</div>
            <div class="row"><strong>{{ __('supplier_orders.asn_documents.shipping_notice') }}</strong> {{ $asn->asn_number }} &nbsp; <strong>{{ __('supplier_orders.asn_documents.type') }}</strong> {{ $label['type'] }}@if ($label['weight']) &nbsp; <strong>{{ __('supplier_orders.asn_documents.gross_weight') }}</strong> {{ $label['weight'] }} kg @endif</div>
            <div class="row big">{{ __('supplier_orders.asn_documents.contents') }}: {{ implode(', ', $label['contents']) }}</div>
            <div class="barcode"><img src="{{ $label['barcode'] }}" alt="{{ $label['readable'] }}"></div>
            <div class="readable">SSCC {{ $label['readable'] }}</div>
        </div>
    @endforeach
</body>
</html>
