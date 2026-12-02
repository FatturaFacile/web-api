<?php

declare(strict_types=1);

namespace Modules\StrategicFinancialPlanning\Application\Services;

use Illuminate\Support\Str;
use Modules\StrategicFinancialPlanning\Http\Resources\PlanResource;
use Modules\StrategicFinancialPlanning\Models\FinancialPlan;

/**
 * Gathers the projection of a scenario, the scenario comparison and the plan inputs, and renders the Excel bank model or the PDF board pack.
 */
final readonly class ExportService
{
    public function __construct(
        private SimulationService $simulation,
        private PlanService $plans,
        private ExcelModelExporter $excel,
        private BoardPackPdfExporter $pdf,
    ) {}

    /**
     * @return array{content: string, filename: string, mime: string}
     */
    public function excel(string $planId, string $scenarioId, string $locale): array
    {
        [$simulation, $comparison, $plan] = $this->data($planId, $scenarioId);

        return [
            'content' => $this->excel->build($simulation, $comparison, $plan, $locale),
            'filename' => $this->filename($simulation, 'xlsx'),
            'mime' => 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet',
        ];
    }

    /**
     * @return array{content: string, filename: string, mime: string}
     */
    public function pdf(string $planId, string $scenarioId, string $locale): array
    {
        [$simulation, $comparison] = $this->data($planId, $scenarioId);

        return [
            'content' => $this->pdf->build($simulation, $comparison, $locale),
            'filename' => $this->filename($simulation, 'pdf'),
            'mime' => 'application/pdf',
        ];
    }

    /**
     * @return array{0: array<string, mixed>, 1: array<string, mixed>, 2: array<string, mixed>}
     */
    private function data(string $planId, string $scenarioId): array
    {
        $simulation = $this->simulation->simulate($planId, $scenarioId, ['with_sensitivity' => false], null);
        $comparison = $this->simulation->compare($planId, null);
        $plan = $this->plans->find($planId);

        return [$simulation, $comparison, $this->planData($plan)];
    }

    /**
     * @return array<string, mixed>
     */
    private function planData(FinancialPlan $plan): array
    {
        return (new PlanResource($plan))->resolve();
    }

    /**
     * @param  array<string, mixed>  $simulation
     */
    private function filename(array $simulation, string $extension): string
    {
        $scenario = $simulation['scenario']['kind'] === 'custom' ? (string) $simulation['scenario']['name'] : (string) $simulation['scenario']['kind'];

        return Str::slug('financial-plan-'.$simulation['plan']['name'].'-'.$scenario).'.'.$extension;
    }
}
