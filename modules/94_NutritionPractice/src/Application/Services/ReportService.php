<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Application\Services;

use App\Contracts\PdfGenerator;
use Modules\NutritionPractice\Domain\Exceptions\NutritionException;
use Modules\NutritionPractice\Domain\Services\TrendChartSvg;
use Modules\NutritionPractice\Models\BiaMeasurement;

/**
 * The patient report (PDF): summary, current against previous visit, the trend charts (embedded SVG), the recommendations of the practitioner and the
 * active meal plan with its weekly shopping list. All headings come from the NUTRITION.REPORT.* rows of the translation store in the active language.
 */
final class ReportService
{
    public function __construct(
        private readonly PdfGenerator $pdf,
        private readonly RecordService $records,
        private readonly MeasurementService $measurements,
        private readonly MealPlanService $plans,
        private readonly NutritionDictionary $dictionary,
        private readonly TrendChartSvg $charts,
    ) {}

    /**
     * @return array{content: string, filename: string}
     *
     * @throws NutritionException record_not_found
     */
    public function patientReport(string $recordId, string $locale): array
    {
        $record = $this->records->find($recordId);
        $comparison = $this->measurements->compare($recordId);
        $trend = $this->measurements->trend($recordId)['points'];
        $plan = $this->plans->published($recordId);
        $latest = BiaMeasurement::query()->where('nutrition_record_id', $recordId)->orderByDesc('measured_at')->first();
        $language = $this->dictionary->language($locale);

        $labels = [];

        foreach ($trend as $point) {
            $labels[] = substr((string) $point['measured_at'], 0, 10);
        }

        $series = static fn (string $name, string $color, string $key): array => ['name' => $name, 'color' => $color, 'values' => array_map(static fn (array $point): ?float => $point[$key], $trend)];
        $text = $this->dictionary->texts($language);
        $label = static fn (string $key): string => $text['NUTRITION.REPORT.'.$key] ?? $key;

        $charts = [
            $this->embed($this->charts->line($label('CHART_WEIGHT_BMI'), $labels, [$series($label('WEIGHT'), '#2563eb', 'weight_kg'), $series($label('BMI'), '#dc2626', 'bmi')])),
            $this->embed($this->charts->line($label('CHART_COMPOSITION'), $labels, [$series($label('FAT_MASS'), '#d97706', 'fat_mass_kg'), $series($label('FAT_FREE_MASS'), '#059669', 'fat_free_mass_kg')])),
            $this->embed($this->charts->line($label('CHART_HYDRATION'), $labels, [$series($label('TBW'), '#0891b2', 'tbw_liters'), $series($label('ECW'), '#7c3aed', 'ecw_liters'), $series($label('ICW'), '#65a30d', 'icw_liters')])),
            $this->embed($this->charts->line($label('CHART_PHASE_ANGLE'), $labels, [$series($label('PHASE_ANGLE'), '#be185d', 'phase_angle_deg')])),
        ];

        $content = $this->pdf->render('nutrition::report', [
            'text' => $text,
            'language' => $language,
            'record' => $record,
            'latest' => $latest,
            'comparison' => $comparison,
            'charts' => $charts,
            'plan' => $plan,
            'totals' => $plan === null ? null : $this->plans->totals((string) $plan->id),
            'shopping' => $plan?->shoppingList,
            'generatedAt' => now()->format('Y-m-d H:i'),
        ]);

        return ['content' => $content, 'filename' => 'nutrition-report-'.$record->record_code.'.pdf'];
    }

    private function embed(string $svg): string
    {
        return 'data:image/svg+xml;base64,'.base64_encode($svg);
    }
}
