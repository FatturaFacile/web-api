<!DOCTYPE html>
<html>
<head>
    <meta charset="utf-8">
    <style>
        body { font-family: DejaVu Sans, sans-serif; font-size: 9px; color: #1f2937; }
        h1 { font-size: 16px; margin: 0 0 4px 0; }
        h2 { font-size: 11px; margin: 14px 0 4px 0; border-bottom: 1px solid #9ca3af; padding-bottom: 2px; }
        table { width: 100%; border-collapse: collapse; }
        th { background: #e5e7eb; text-align: left; padding: 3px; border: 1px solid #9ca3af; }
        td { padding: 3px; border: 1px solid #d1d5db; vertical-align: top; }
        .muted { color: #6b7280; }
        .ok { color: #047857; font-weight: bold; }
        .ko { color: #b91c1c; font-weight: bold; }
        .hash { font-family: DejaVu Sans Mono, monospace; font-size: 6px; word-break: break-all; }
    </style>
</head>
<body>
    <h1>{{ $report['title'] }}</h1>
    <div class="muted">{{ $text['EAM.REG.REGULATION'] ?? 'EAM.REG.REGULATION' }}: {{ $report['regulation'] }}</div>
    <div class="muted">{{ $text['EAM.REG.AUTHORITIES'] ?? 'EAM.REG.AUTHORITIES' }}: {{ implode(', ', $report['authority_bodies']) }}</div>
    <div class="muted">{{ $text['EAM.REG.GENERATED'] ?? 'EAM.REG.GENERATED' }}: {{ $report['generated_at'] }}</div>
    <div class="{{ $report['chain_valid'] ? 'ok' : 'ko' }}">
        {{ $report['chain_valid'] ? ($text['EAM.REG.CHAIN_VALID'] ?? 'EAM.REG.CHAIN_VALID') : ($text['EAM.REG.CHAIN_BROKEN'] ?? 'EAM.REG.CHAIN_BROKEN') }}
    </div>

    <h2>{{ $text['EAM.REG.SECTION_ENTRIES'] ?? 'EAM.REG.SECTION_ENTRIES' }}</h2>
    <table>
        <thead>
            <tr>
                <th>{{ $text['EAM.REG.COL_DATE'] ?? 'EAM.REG.COL_DATE' }}</th>
                <th>{{ $text['EAM.REG.COL_ASSET'] ?? 'EAM.REG.COL_ASSET' }}</th>
                <th>{{ $text['EAM.REG.COL_TYPE'] ?? 'EAM.REG.COL_TYPE' }}</th>
                <th>{{ $text['EAM.REG.COL_REFERENCE'] ?? 'EAM.REG.COL_REFERENCE' }}</th>
                <th>{{ $text['EAM.REG.COL_OUTCOME'] ?? 'EAM.REG.COL_OUTCOME' }}</th>
                <th>{{ $text['EAM.REG.COL_INSPECTOR'] ?? 'EAM.REG.COL_INSPECTOR' }}</th>
                <th>{{ $text['EAM.REG.COL_NEXT'] ?? 'EAM.REG.COL_NEXT' }}</th>
                <th>{{ $text['EAM.REG.COL_HASH'] ?? 'EAM.REG.COL_HASH' }}</th>
            </tr>
        </thead>
        <tbody>
            @foreach ($report['entries'] as $entry)
                <tr>
                    <td>{{ substr($entry['signed_at'], 0, 16) }}</td>
                    <td>{{ $entry['asset_code'] }} {{ $entry['asset_name'] }}@if ($entry['work_order_number']) <span class="muted">({{ $entry['work_order_number'] }})</span>@endif</td>
                    <td>{{ $entry['inspection_type'] }}</td>
                    <td>{{ $entry['regulation_reference'] }}</td>
                    <td>{{ $entry['outcome_label'] }}</td>
                    <td>{{ $entry['inspector_name'] }}@if ($entry['inspector_license_or_body']) <span class="muted">({{ $entry['inspector_license_or_body'] }})</span>@endif</td>
                    <td>{{ $entry['next_mandatory_inspection_date'] }}</td>
                    <td class="hash">{{ $entry['entry_hash'] }}</td>
                </tr>
            @endforeach
        </tbody>
    </table>

    <h2>{{ $text['EAM.REG.SECTION_DUE'] ?? 'EAM.REG.SECTION_DUE' }}</h2>
    <table>
        <thead>
            <tr>
                <th>{{ $text['EAM.REG.COL_ASSET'] ?? 'EAM.REG.COL_ASSET' }}</th>
                <th>{{ $text['EAM.REG.COL_TYPE'] ?? 'EAM.REG.COL_TYPE' }}</th>
                <th>{{ $text['EAM.REG.COL_BODY'] ?? 'EAM.REG.COL_BODY' }}</th>
                <th>{{ $text['EAM.REG.COL_DUE'] ?? 'EAM.REG.COL_DUE' }}</th>
                <th>{{ $text['EAM.REG.COL_STATUS'] ?? 'EAM.REG.COL_STATUS' }}</th>
            </tr>
        </thead>
        <tbody>
            @foreach ($report['due_inspections'] as $due)
                <tr>
                    <td>{{ $due['asset_code'] }} {{ $due['asset_name'] }}</td>
                    <td>{{ $due['inspection_type'] }}</td>
                    <td>{{ $due['inspecting_body'] }}</td>
                    <td>{{ $due['next_due_on'] }}</td>
                    <td class="{{ $due['status'] === 'ok' ? 'ok' : 'ko' }}">{{ $due['status_label'] }}@foreach ($due['findings'] as $finding) · {{ $finding }}@endforeach</td>
                </tr>
            @endforeach
        </tbody>
    </table>

    @if (count($report['tax_credit_assets']) > 0)
        <h2>{{ $text['EAM.REG.SECTION_TAX_CREDIT'] ?? 'EAM.REG.SECTION_TAX_CREDIT' }}</h2>
        <table>
            <thead>
                <tr>
                    <th>{{ $text['EAM.REG.COL_ASSET'] ?? 'EAM.REG.COL_ASSET' }}</th>
                    <th>{{ $text['EAM.REG.COL_PROGRAM'] ?? 'EAM.REG.COL_PROGRAM' }}</th>
                    <th>{{ $text['EAM.REG.COL_APPRAISAL'] ?? 'EAM.REG.COL_APPRAISAL' }}</th>
                    <th>{{ $text['EAM.REG.COL_STATUS'] ?? 'EAM.REG.COL_STATUS' }}</th>
                </tr>
            </thead>
            <tbody>
                @foreach ($report['tax_credit_assets'] as $asset)
                    <tr>
                        <td>{{ $asset['asset_code'] }} {{ $asset['asset_name'] }}</td>
                        <td>{{ $asset['program'] }}</td>
                        <td>{{ $asset['appraisal_reference'] }} {{ $asset['appraisal_date'] }}</td>
                        <td class="{{ count($asset['findings']) === 0 ? 'ok' : 'ko' }}">{{ count($asset['findings']) === 0 ? ($text['EAM.REG.APPRAISAL_OK'] ?? 'EAM.REG.APPRAISAL_OK') : implode(' · ', $asset['findings']) }}</td>
                    </tr>
                @endforeach
            </tbody>
        </table>
    @endif
</body>
</html>
