<!DOCTYPE html>
<html lang="{{ str_replace('_', '-', app()->getLocale()) }}">
<head>
    <meta charset="utf-8">
    <title>{{ $subject ?: $tenant?->name }}</title>
    <style>
        @page { margin: 28mm 22mm 24mm 22mm; }
        body { font-family: 'DejaVu Sans', sans-serif; font-size: 11px; color: #1f2933; line-height: 1.5; }
        .letterhead td { border: 0; padding: 0; vertical-align: top; }
        .letterhead { width: 100%; border-bottom: 1px solid #cbd2d9; padding-bottom: 8px; margin-bottom: 24px; }
        .right { text-align: right; }
        .muted { color: #7b8794; }
        .subject { font-size: 13px; font-weight: bold; margin: 24px 0 16px 0; }
        .body { white-space: normal; }
        @if (! empty($branding['primary_color'])) .subject, .company { color: {{ $branding['primary_color'] }}; } @endif
        footer { position: fixed; bottom: -14mm; left: 0; right: 0; text-align: center; font-size: 8px; color: #7b8794; }
    </style>
</head>
<body>
    <footer>
        @if (! empty($branding['footer_text'])) {{ $branding['footer_text'] }}<br> @endif
        {{ $tenant?->legal_name ?: $tenant?->name }}
        @if ($tenant?->vat_number) · {{ __('pdf.vat_number') }} {{ $tenant->vat_number }} @endif
    </footer>

    <table class="letterhead" role="presentation">
        <tr>
            <td style="width: 60%">
                @if (! empty($branding['logo_data_uri'])) <img src="{{ $branding['logo_data_uri'] }}" alt="" style="max-height: 55px; max-width: 180px"><br> @endif
                <strong class="company" style="font-size: 13px">{{ $tenant?->legal_name ?: $tenant?->name }}</strong><br>
                @foreach ($tenant_address_lines as $line) {{ $line }}<br> @endforeach
                @if ($tenant?->vat_number) {{ __('pdf.vat_number') }}: {{ $tenant->vat_number }}<br> @endif
            </td>
            <td style="width: 40%" class="right muted">{{ $date }}</td>
        </tr>
    </table>

    @if ($recipient_name)
        <p><strong>{{ $recipient_name }}</strong></p>
    @endif

    @if ($subject)
        <p class="subject">{{ $subject }}</p>
    @endif

    <div class="body">{!! nl2br(e($body)) !!}</div>
</body>
</html>
