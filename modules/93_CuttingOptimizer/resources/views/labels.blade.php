<!DOCTYPE html>
<html lang="{{ app()->getLocale() }}">
<head>
    <meta charset="utf-8">
    <title>{{ $job->job_code }}</title>
    <style>
        body { font-family: DejaVu Sans, sans-serif; font-size: 10px; color: #111; }
        h1 { font-size: 15px; margin: 0 0 4px; }
        h2 { font-size: 12px; margin: 12px 0 4px; }
        table { width: 100%; border-collapse: collapse; margin-bottom: 8px; }
        th, td { border: 1px solid #888; padding: 2px 4px; text-align: left; }
        th { background: #eee; }
        .label { display: inline-block; width: 46%; border: 1px dashed #444; padding: 6px; margin: 4px; vertical-align: top; page-break-inside: avoid; }
        .label img { height: 34px; }
        .qr { height: 54px !important; float: right; }
        .remnant { border-color: #16a34a; }
        .page-break { page-break-before: always; }
    </style>
</head>
<body>
    <h1>{{ __('cutting_optimizer.pdf.cut_sheet') }} — {{ $job->job_code }}</h1>
    <p>{{ $job->name }} · {{ $job->material }} @if($job->thickness_mm > 0)· {{ $job->thickness_mm }} mm @endif· {{ __('cutting_optimizer.pdf.yield') }} {{ $job->yield_percent }}%</p>

    @foreach ($patterns as $entry)
        @php($pattern = $entry['pattern'])
        <h2>{{ __('cutting_optimizer.pdf.pattern') }} {{ $pattern->sequence }} — {{ $entry['stock_label'] }} ({{ $pattern->stock_length_mm }} × {{ $pattern->stock_width_mm }} mm) · {{ $pattern->yield_percent }}%</h2>
        <table>
            <thead>
                <tr>
                    <th>{{ __('cutting_optimizer.pdf.step') }}</th>
                    <th>{{ __('cutting_optimizer.pdf.piece') }}</th>
                    <th>{{ __('cutting_optimizer.pdf.length') }}</th>
                    <th>{{ __('cutting_optimizer.pdf.width') }}</th>
                    <th>{{ __('cutting_optimizer.pdf.angles') }}</th>
                    <th>{{ __('cutting_optimizer.pdf.position') }}</th>
                    <th>{{ __('cutting_optimizer.pdf.assembly') }}</th>
                </tr>
            </thead>
            <tbody>
                @foreach ($entry['placements'] as $placement)
                    <tr>
                        <td>{{ $placement->step_sequence }}</td>
                        <td>{{ $placement->piece_index + 1 }} {{ $placement->demandItem?->label }}</td>
                        <td>{{ $placement->length_mm }}</td>
                        <td>{{ $placement->width_mm }}</td>
                        <td>{{ $placement->left_angle_deg }}° / {{ $placement->right_angle_deg }}°</td>
                        <td>{{ $placement->x_mm }}, {{ $placement->y_mm }}</td>
                        <td>{{ $placement->demandItem?->assembly_position }}</td>
                    </tr>
                @endforeach
            </tbody>
        </table>
    @endforeach

    <div class="page-break"></div>
    <h2>{{ __('cutting_optimizer.pdf.piece_labels') }}</h2>
    @foreach ($pieces as $label)
        <div class="label">
            <img class="qr" src="{{ $label['qr_src'] }}" alt="QR">
            <strong>{{ $label['job_code'] }} · P{{ $label['pattern_sequence'] }}-{{ $label['piece_index'] }}</strong><br>
            {{ $label['label'] }} @if($label['customer'])· {{ $label['customer'] }} @endif<br>
            {{ __('cutting_optimizer.pdf.assembly') }}: {{ $label['assembly_position'] }}<br>
            {{ $label['length_mm'] }} × {{ $label['width_mm'] }} mm · {{ $label['left_angle_deg'] }}° / {{ $label['right_angle_deg'] }}°<br>
            <img src="{{ $label['barcode_src'] }}" alt="Code128"><br>{{ $label['barcode']['value'] }}
        </div>
    @endforeach

    @if (count($remnants) > 0)
        <div class="page-break"></div>
        <h2>{{ __('cutting_optimizer.pdf.remnant_labels') }}</h2>
        @foreach ($remnants as $label)
            <div class="label remnant">
                <img class="qr" src="{{ $label['qr_src'] }}" alt="QR">
                <strong>{{ $label['barcode']['value'] }}</strong><br>
                {{ $label['length_mm'] }} × {{ $label['width_mm'] }} × {{ $label['thickness_mm'] }} mm<br>
                {{ __('cutting_optimizer.pdf.value') }}: {{ number_format((float) $label['unit_cost'], 2) }}<br>
                <img src="{{ $label['barcode_src'] }}" alt="Code128">
            </div>
        @endforeach
    @endif
</body>
</html>
