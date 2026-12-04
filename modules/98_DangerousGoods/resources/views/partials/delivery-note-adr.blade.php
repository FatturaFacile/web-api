@if (! empty($adr))
    @php($evaluation = $adr['evaluation'])
    @php($text = $adr['text'])
    <h2>{{ $text['SECTION_TITLE'] ?? '' }}</h2>
    <table role="presentation">
        <thead>
            <tr>
                <th style="width: 6%">{{ $text['COL_LINE'] ?? '' }}</th>
                <th>{{ $text['COL_DESCRIPTION'] ?? '' }}</th>
                <th style="width: 12%">{{ $text['COL_QUANTITY'] ?? '' }}</th>
            </tr>
        </thead>
        <tbody>
            @foreach ($evaluation['lines'] as $index => $line)
                <tr>
                    <td>{{ $index + 1 }}</td>
                    <td>{{ $line['official_description'] }}@if ($line['is_limited_quantity']) - LQ @endif @if ($line['is_excepted_quantity']) - EQ @endif</td>
                    <td>{{ rtrim(rtrim(number_format($line['net_quantity'], 3, '.', ''), '0'), '.') }} {{ $line['quantity_basis'] }}</td>
                </tr>
            @endforeach
        </tbody>
    </table>

    <h2>{{ $text['SUMMARY_TITLE'] ?? '' }}</h2>
    <table role="presentation">
        <thead>
            <tr>
                <th>{{ $text['COL_CATEGORY'] ?? '' }}</th>
                <th>{{ $text['COL_NET_QUANTITY'] ?? '' }}</th>
                <th>{{ $text['COL_MULTIPLIER'] ?? '' }}</th>
                <th>{{ $text['COL_POINTS'] ?? '' }}</th>
            </tr>
        </thead>
        <tbody>
            @foreach ($evaluation['points']['category_breakdown'] as $row)
                @if ($row['lines'] > 0)
                    <tr>
                        <td>{{ $row['category'] }}</td>
                        <td>{{ rtrim(rtrim(number_format($row['net_quantity'], 3, '.', ''), '0'), '.') }}</td>
                        <td>{{ $row['multiplier'] ?? '∞' }}</td>
                        <td>{{ rtrim(rtrim(number_format($row['points'], 3, '.', ''), '0'), '.') }}</td>
                    </tr>
                @endif
            @endforeach
            <tr>
                <td colspan="3"><strong>{{ $text['TOTAL_POINTS'] ?? '' }}</strong></td>
                <td><strong>{{ rtrim(rtrim(number_format($evaluation['points']['total_points'], 3, '.', ''), '0'), '.') }} / {{ $evaluation['points']['threshold'] }}</strong></td>
            </tr>
            <tr>
                <td colspan="3">{{ $text['TUNNEL_CODE'] ?? '' }}</td>
                <td>{{ $evaluation['points']['restrictive_tunnel_code'] !== null ? '('.$evaluation['points']['restrictive_tunnel_code'].')' : '' }}</td>
            </tr>
        </tbody>
    </table>
    @foreach ($evaluation['statements'] as $statement)
        <p>{{ $statement }}</p>
    @endforeach
@endif
