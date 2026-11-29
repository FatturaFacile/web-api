@php
    $t = static fn (string $key): string => $text['NUTRITION.REPORT.'.$key] ?? $key;
    $metrics = $comparison['metrics'];
    $rows = [
        ['WEIGHT', 'weight_kg', 1], ['BMI', 'bmi', 1], ['WAIST', 'waist_cm', 1], ['HIP', 'hip_cm', 1], ['WHR', 'whr', 3], ['FAT_MASS_PCT', 'fat_mass_pct', 1],
        ['FAT_FREE_MASS', 'fat_free_mass_kg', 1], ['TBW', 'tbw_liters', 1], ['ECW', 'ecw_liters', 1], ['ECW_TBW', 'ecw_tbw_ratio', 3], ['PHASE_ANGLE', 'phase_angle_deg', 1],
        ['BMR_MIFFLIN', 'bmr_mifflin_kcal', 0], ['BMR_KATCH', 'bmr_katch_mcardle_kcal', 0], ['TDEE', 'tdee_kcal', 0],
    ];
    $fmt = static fn (?float $value, int $decimals): string => $value === null ? '–' : number_format($value, $decimals, '.', '');
    $slots = [];
    if ($plan !== null) {
        foreach ($plan->items as $item) {
            $slots[$item->day_of_week][] = $item;
        }
        ksort($slots);
    }
@endphp
<!DOCTYPE html>
<html lang="{{ $language }}">
<head>
    <meta charset="utf-8">
    <title>{{ $t('TITLE') }} {{ $record->record_code }}</title>
    <style>
        body { font-family: DejaVu Sans, sans-serif; font-size: 10px; color: #1f2937; }
        h1 { font-size: 18px; margin: 0 0 4px 0; color: #14532d; }
        h2 { font-size: 12px; margin: 16px 0 6px 0; padding-bottom: 2px; border-bottom: 1px solid #86efac; color: #14532d; }
        table { width: 100%; border-collapse: collapse; margin-bottom: 6px; }
        th, td { border: 1px solid #d1d5db; padding: 3px 5px; text-align: left; vertical-align: top; }
        th { background: #f0fdf4; }
        td.num, th.num { text-align: right; }
        .muted { color: #6b7280; }
        .chart { margin: 4px 0; }
        .footer { margin-top: 18px; font-size: 8px; color: #6b7280; border-top: 1px solid #d1d5db; padding-top: 4px; }
    </style>
</head>
<body>
    <h1>{{ $t('TITLE') }}</h1>
    <div class="muted">{{ $t('GENERATED') }} {{ $generatedAt }}</div>

    <h2>{{ $t('SUMMARY') }}</h2>
    <table>
        <tr><th>{{ $t('PATIENT') }}</th><td>{{ $record->patient_name }}</td><th>{{ $t('CODE') }}</th><td>{{ $record->record_code }}</td></tr>
        <tr>
            <th>{{ $t('BIRTH_DATE') }}</th><td>{{ $record->birth_date->format('d.m.Y') }}</td>
            <th>{{ $t('SEX') }}</th><td>{{ $text['NUTRITION.V.BIOLOGICAL_SEX.'.$record->biological_sex->value] ?? $record->biological_sex->value }}</td>
        </tr>
        <tr>
            <th>{{ $t('HEIGHT') }}</th><td>{{ number_format((float) $record->height_cm, 1, '.', '') }}</td>
            <th>{{ $t('CATEGORY') }}</th><td>{{ $text['NUTRITION.V.PRACTITIONER_CATEGORY.'.$record->practitioner_category->value] ?? $record->practitioner_category->value }}</td>
        </tr>
        @if ($latest !== null)
            <tr><th>{{ $t('LAST_VISIT') }}</th><td colspan="3">{{ $latest->measured_at->format('d.m.Y') }}</td></tr>
        @endif
    </table>

    <h2>{{ $t('VISIT_COMPARISON') }}</h2>
    @if ($comparison['current'] === null)
        <p class="muted">{{ $t('NO_DATA') }}</p>
    @else
        <table>
            <thead>
                <tr><th>{{ $t('METRIC') }}</th><th class="num">{{ $t('PREVIOUS') }}</th><th class="num">{{ $t('CURRENT') }}</th><th class="num">{{ $t('DELTA') }}</th></tr>
            </thead>
            <tbody>
                @foreach ($rows as [$label, $column, $decimals])
                    @php($metric = $metrics[$column])
                    <tr>
                        <td>{{ $t($label) }}</td>
                        <td class="num">{{ $fmt($metric['previous'], $decimals) }}</td>
                        <td class="num">{{ $fmt($metric['current'], $decimals) }}</td>
                        <td class="num">{{ $metric['delta'] === null ? '–' : ($metric['delta'] > 0 ? '+' : '').number_format($metric['delta'], $decimals, '.', '') }}</td>
                    </tr>
                @endforeach
            </tbody>
        </table>
    @endif

    <h2>{{ $t('TRENDS') }}</h2>
    @foreach ($charts as $chart)
        <div class="chart"><img src="{{ $chart }}" width="520" height="220" alt=""></div>
    @endforeach

    <h2>{{ $t('RECOMMENDATIONS') }}</h2>
    @if ($latest !== null && trim((string) $latest->practitioner_notes) !== '')
        <p>{!! nl2br(e((string) $latest->practitioner_notes)) !!}</p>
    @else
        <p class="muted">{{ $t('NO_RECOMMENDATIONS') }}</p>
    @endif

    @if ($plan !== null)
        <h2>{{ $t('MEAL_PLAN') }}: {{ $plan->title }}</h2>
        <table>
            <thead>
                <tr>
                    <th>{{ $t('SLOT') }}</th><th>{{ $t('FOOD') }}</th><th class="num">{{ $t('GRAMS') }}</th><th class="num">{{ $t('KCAL') }}</th>
                    <th class="num">{{ $t('PROTEINS') }}</th><th class="num">{{ $t('CARBS') }}</th><th class="num">{{ $t('FATS') }}</th>
                </tr>
            </thead>
            <tbody>
                @foreach ($slots as $day => $items)
                    <tr><th colspan="7">{{ $text['NUTRITION.DAY.'.$day] ?? $day }}</th></tr>
                    @foreach ($items as $item)
                        <tr>
                            <td>{{ $text['NUTRITION.V.MEAL_SLOT.'.$item->meal_slot->value] ?? $item->meal_slot->value }}</td>
                            <td>{{ $item->food_name }}</td>
                            <td class="num">{{ number_format((float) $item->quantity_grams, 0, '.', '') }}</td>
                            <td class="num">{{ number_format((float) $item->kcal, 0, '.', '') }}</td>
                            <td class="num">{{ number_format((float) $item->proteins_g, 1, '.', '') }}</td>
                            <td class="num">{{ number_format((float) $item->carbs_g, 1, '.', '') }}</td>
                            <td class="num">{{ number_format((float) $item->fats_g, 1, '.', '') }}</td>
                        </tr>
                    @endforeach
                @endforeach
            </tbody>
        </table>
        @if ($totals !== null)
            <table>
                <tr>
                    <th>{{ $t('DAILY_AVERAGE') }}</th>
                    <td class="num">{{ number_format($totals['daily_average']['kcal'], 0, '.', '') }} {{ $t('KCAL') }}</td>
                    <td class="num">{{ $t('PROTEINS') }} {{ number_format($totals['daily_average']['proteins_g'], 1, '.', '') }}</td>
                    <td class="num">{{ $t('CARBS') }} {{ number_format($totals['daily_average']['carbs_g'], 1, '.', '') }}</td>
                    <td class="num">{{ $t('FATS') }} {{ number_format($totals['daily_average']['fats_g'], 1, '.', '') }}</td>
                    <td class="num">{{ $t('FIBER') }} {{ number_format($totals['daily_average']['fiber_g'], 1, '.', '') }}</td>
                </tr>
                @if ($totals['daily_kcal_target'])
                    <tr><th>{{ $t('TARGET') }}</th><td class="num" colspan="5">{{ $totals['daily_kcal_target'] }}</td></tr>
                @endif
            </table>
        @endif

        @if ($shopping !== null)
            <h2>{{ $t('SHOPPING_LIST') }}</h2>
            <table>
                <thead><tr><th>{{ $t('FOOD') }}</th><th class="num">{{ $t('GRAMS') }}</th><th class="num">{{ $t('UNITS') }}</th></tr></thead>
                <tbody>
                    @php($category = null)
                    @foreach ($shopping->items as $line)
                        @if ($line['category'] !== $category)
                            @php($category = $line['category'])
                            <tr><th colspan="3">{{ $text['NUTRITION.V.FOOD_CATEGORY.'.$category] ?? $category }}</th></tr>
                        @endif
                        <tr>
                            <td>{{ $line['food_name'] }}</td>
                            <td class="num">{{ number_format((float) $line['grams'], 0, '.', '') }}</td>
                            <td class="num">{{ $line['units'] ?? '–' }}</td>
                        </tr>
                    @endforeach
                </tbody>
            </table>
        @endif
    @endif

    <div class="footer">{{ $t('CONFIDENTIAL') }}</div>
</body>
</html>
