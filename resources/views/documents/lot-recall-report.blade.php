<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8">
    <title>Recall Dossier - {{ $dossier['lot_number'] ?? '' }}</title>
    <style>
        body { font-family: DejaVu Sans, sans-serif; font-size: 11px; color: #1e293b; margin: 24px; }
        h1 { font-size: 18px; margin: 0 0 6px; color: #991b1b; }
        h2 { font-size: 13px; margin: 18px 0 6px; color: #0f172a; border-bottom: 1px solid #cbd5e1; padding-bottom: 3px; }
        .meta { width: 100%; border-collapse: collapse; margin-bottom: 12px; }
        .meta td { padding: 4px 6px; border: 1px solid #e2e8f0; }
        .kpis { width: 100%; border-collapse: collapse; margin-bottom: 14px; }
        .kpis td { width: 25%; padding: 8px; border: 1px solid #cbd5e1; background: #f8fafc; text-align: center; }
        .kpi-val { font-size: 14px; font-weight: bold; color: #0f172a; }
        .kpi-lbl { font-size: 9px; color: #64748b; text-transform: uppercase; }
        table.data { width: 100%; border-collapse: collapse; margin-top: 6px; }
        table.data th { background: #f1f5f9; text-align: left; padding: 5px 6px; border: 1px solid #cbd5e1; font-size: 10px; }
        table.data td { padding: 4px 6px; border: 1px solid #e2e8f0; font-size: 10px; }
        .badge { display: inline-block; padding: 2px 6px; border-radius: 3px; font-size: 9px; font-weight: bold; text-transform: uppercase; }
        .badge-danger { background: #fee2e2; color: #991b1b; }
        .badge-ok { background: #dcfce7; color: #166534; }
    </style>
</head>
<body>
    <h1>REGULATORY LOT &amp; SERIAL RECALL DOSSIER</h1>
    <p style="margin:0 0 12px;color:#64748b;">Generated: {{ $dossier['generated_at'] ?? '' }}</p>

    <table class="meta">
        <tr>
            <td><strong>Subject Lot / Serial:</strong> {{ $dossier['lot_number'] ?? '' }}</td>
            <td><strong>SKU / Item:</strong> {{ $dossier['sku'] ?? '-' }} — {{ $dossier['item_name'] ?? '-' }}</td>
        </tr>
        <tr>
            <td><strong>Compliance Status:</strong>
                <span class="badge {{ ($dossier['compliance_status'] ?? '') === 'released' ? 'badge-ok' : 'badge-danger' }}">
                    {{ strtoupper((string) ($dossier['compliance_status'] ?? 'released')) }}
                </span>
            </td>
            <td><strong>Origin Supplier / CoA:</strong> {{ $dossier['supplier_name'] ?? '-' }} / {{ $dossier['coa_reference'] ?? '-' }}</td>
        </tr>
        @if(!empty($dossier['block_reason']))
        <tr>
            <td colspan="2"><strong>Block / Quarantine Reason:</strong> {{ $dossier['block_reason'] }}</td>
        </tr>
        @endif
    </table>

    @php($kpis = $dossier['kpis'] ?? [])
    <table class="kpis">
        <tr>
            <td><div class="kpi-val">{{ $kpis['total_received'] ?? '0' }}</div><div class="kpi-lbl">Total Received</div></td>
            <td><div class="kpi-val">{{ $kpis['total_consumed_in_production'] ?? '0' }}</div><div class="kpi-lbl">Consumed in Production</div></td>
            <td><div class="kpi-val">{{ $kpis['total_shipped'] ?? '0' }}</div><div class="kpi-lbl">Shipped to Customers</div></td>
            <td><div class="kpi-val">{{ $kpis['remaining_on_hand'] ?? '0' }}</div><div class="kpi-lbl">Remaining in Stock</div></td>
        </tr>
    </table>

    <h2>Affected Customers &amp; Outbound Deliveries ({{ count($dossier['customer_deliveries'] ?? []) }})</h2>
    <table class="data">
        <thead>
            <tr>
                <th>Customer</th>
                <th>VAT</th>
                <th>DDT No.</th>
                <th>DDT Date</th>
                <th>Invoice No.</th>
                <th>Lot</th>
                <th>Qty</th>
            </tr>
        </thead>
        <tbody>
            @forelse(($dossier['customer_deliveries'] ?? []) as $row)
            <tr>
                <td>{{ $row['customer_name'] ?? '-' }}</td>
                <td>{{ $row['customer_vat'] ?? '-' }}</td>
                <td>{{ $row['ddt_number'] ?? '-' }}</td>
                <td>{{ $row['ddt_date'] ?? '-' }}</td>
                <td>{{ $row['invoice_number'] ?? '-' }}</td>
                <td>{{ $row['lot_number'] ?? '-' }}</td>
                <td>{{ $row['quantity_delivered'] ?? '0' }}</td>
            </tr>
            @empty
            <tr><td colspan="7">No outbound customer deliveries recorded.</td></tr>
            @endforelse
        </tbody>
    </table>

    <h2>Warehouse Stock Breakdown ({{ count($dossier['warehouse_breakdown'] ?? []) }})</h2>
    <table class="data">
        <thead>
            <tr>
                <th>Lot</th>
                <th>SKU</th>
                <th>Warehouse</th>
                <th>Bin</th>
                <th>Status</th>
                <th>On Hand</th>
                <th>Reserved</th>
                <th>Available</th>
            </tr>
        </thead>
        <tbody>
            @forelse(($dossier['warehouse_breakdown'] ?? []) as $row)
            <tr>
                <td>{{ $row['lot_number'] ?? '-' }}</td>
                <td>{{ $row['sku'] ?? '-' }}</td>
                <td>{{ $row['warehouse_name'] ?? ($row['warehouse_id'] ?? '-') }}</td>
                <td>{{ $row['bin_code'] ?? ($row['bin_barcode'] ?? '-') }}</td>
                <td>{{ $row['compliance_status'] ?? '-' }}</td>
                <td>{{ $row['on_hand'] ?? '0' }}</td>
                <td>{{ $row['reserved'] ?? '0' }}</td>
                <td>{{ $row['available'] ?? '0' }}</td>
            </tr>
            @empty
            <tr><td colspan="8">No remaining warehouse stock.</td></tr>
            @endforelse
        </tbody>
    </table>
</body>
</html>
