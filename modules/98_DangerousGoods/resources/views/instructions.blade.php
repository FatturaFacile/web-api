<!DOCTYPE html>
<html lang="{{ $language }}">
<head>
    <meta charset="utf-8">
    <title>{{ $text['TITLE'] ?? '' }}</title>
    <style>
        body { font-family: DejaVu Sans, sans-serif; font-size: 10px; color: #111; }
        h1 { font-size: 16px; margin: 0 0 4px; }
        h2 { font-size: 12px; margin: 14px 0 4px; border-bottom: 1px solid #999; }
        table { width: 100%; border-collapse: collapse; }
        th, td { border: 1px solid #bbb; padding: 3px 5px; text-align: left; vertical-align: top; }
        ol, ul { margin: 4px 0 4px 16px; padding: 0; }
        .muted { color: #555; }
    </style>
</head>
<body>
    <h1>{{ $text['TITLE'] ?? '' }}</h1>
    <p class="muted">ADR 5.4.3 - {{ $tenant?->name }} - {{ $note->ddt_number }} - {{ $generatedAt }}</p>

    <h2>{{ $text['LOAD'] ?? '' }}</h2>
    <table>
        @foreach ($evaluation['lines'] as $line)
            <tr>
                <td>{{ $line['official_description'] }}</td>
                <td style="width: 14%">{{ rtrim(rtrim(number_format($line['net_quantity'], 3, '.', ''), '0'), '.') }} {{ $line['quantity_basis'] }}</td>
            </tr>
        @endforeach
    </table>

    <h2>{{ $text['CREW'] ?? '' }}</h2>
    <table>
        <tr><td style="width: 25%">{{ $text['DRIVER'] ?? '' }}</td><td>{{ $driver?->driver_name }} {{ $driver ? '('.$driver->cfp_adr_number.' - '.$driver->cfp_adr_expiry_date->toDateString().')' : '' }}</td></tr>
        <tr><td>{{ $text['VEHICLE'] ?? '' }}</td><td>{{ $vehicle?->license_plate ?? $note->carrier_license_plate }}</td></tr>
    </table>

    <h2>{{ $text['ACTIONS_TITLE'] ?? '' }}</h2>
    <p>{{ $text['ACTIONS_INTRO'] ?? '' }}</p>
    <ol>
        @foreach (range(1, 11) as $step)
            <li>{{ $text['ACTION_'.$step] ?? '' }}</li>
        @endforeach
    </ol>

    <h2>{{ $text['CLASSES_TITLE'] ?? '' }}</h2>
    <table>
        @foreach ($classes as $class)
            <tr>
                <td style="width: 8%">{{ $class }}</td>
                <td>{{ $text['CLASS_'.$class] ?? '' }}</td>
            </tr>
        @endforeach
    </table>

    <h2>{{ $text['EQUIPMENT_TITLE'] ?? '' }}</h2>
    <ul>
        @foreach (range(1, 8) as $item)
            <li>{{ $text['EQUIPMENT_'.$item] ?? '' }}</li>
        @endforeach
    </ul>

    @foreach ($evaluation['statements'] as $statement)
        <p>{{ $statement }}</p>
    @endforeach
</body>
</html>
