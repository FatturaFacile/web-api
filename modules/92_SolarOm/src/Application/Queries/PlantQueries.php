<?php

declare(strict_types=1);

namespace Modules\SolarOm\Application\Queries;

use Carbon\CarbonImmutable;
use Modules\SolarOm\Application\Services\DefectFollowUpService;
use Modules\SolarOm\Application\Services\LiveLossService;
use Modules\SolarOm\Application\Services\SlaSettlementService;
use Modules\SolarOm\Models\DailyMetric;
use Modules\SolarOm\Models\Defect;
use Modules\SolarOm\Models\Inspection;
use Modules\SolarOm\Models\ModuleSerial;
use Modules\SolarOm\Models\PlantElement;
use Modules\SolarOm\Models\PlantNode;
use Modules\SolarOm\Models\PlantTwin;
use Modules\SolarOm\Models\WorkOrder;

/**
 * Read models of a plant: the digital twin tree, the IEC 61724-1 time series with the SLA simulation, the thermographic module
 * map and the detail of an anomaly.
 */
final class PlantQueries
{
    private const array StateByDefect = [
        'hot_spot_delta_t_gt_20c' => 'hot_spot',
        'junction_box_overheating' => 'hot_spot',
        'bypass_diode_short_open_substring' => 'bypass_diode',
        'broken_glass_delamination_snail_trails' => 'pid_delamination',
        'pid_potential_induced_degradation' => 'pid_delamination',
        'open_string' => 'open_string',
    ];

    /** Higher wins when a module carries more than one anomaly. */
    private const array StateRank = ['healthy' => 0, 'pid_delamination' => 1, 'bypass_diode' => 2, 'hot_spot' => 3, 'open_string' => 4];

    public function __construct(
        private readonly LiveLossService $liveLoss,
        private readonly SlaSettlementService $sla,
        private readonly DefectFollowUpService $followUp,
    ) {}

    /**
     * Subfield -> MV/LV cabin -> inverter -> MPPT -> string.
     *
     * @return array<string, mixed>
     */
    public function twin(PlantTwin $plant): array
    {
        $nodes = PlantNode::query()->where('plant_id', $plant->id)->orderBy('sort_order')->orderBy('code')->get();
        $elements = PlantElement::query()->where('plant_id', $plant->id)->orderBy('code')->get();
        $moduleCounts = ModuleSerial::query()->where('plant_id', $plant->id)->selectRaw('string_id, COUNT(*) as modules')->groupBy('string_id')->pluck('modules', 'string_id');
        $defectCounts = Defect::query()->where('plant_id', $plant->id)->whereNotNull('string_id')->selectRaw('string_id, COUNT(*) as defects')->groupBy('string_id')->pluck('defects', 'string_id');

        $strings = $elements->where('element_kind', 'string')->groupBy('parent_id');
        $mppts = $elements->where('element_kind', 'mppt')->groupBy('parent_id');
        $inverters = $elements->where('element_kind', 'inverter')->groupBy('node_id');

        $stringRow = static fn (PlantElement $string): array => [
            'id' => (string) $string->id,
            'code' => $string->code,
            'status' => $string->status,
            'modules_count' => (int) $string->modules_count,
            'registered_modules' => (int) ($moduleCounts[$string->id] ?? 0),
            'string_kwp' => $string->string_kwp,
            'expected_impp_a' => $string->expected_impp_a,
            'expected_isc_a' => $string->expected_isc_a,
            'last_current_a' => $string->last_current_a,
            'defects' => (int) ($defectCounts[$string->id] ?? 0),
        ];
        $mpptRow = static fn (PlantElement $mppt): array => [
            'id' => (string) $mppt->id,
            'code' => $mppt->code,
            'status' => $mppt->status,
            'strings' => ($strings->get($mppt->id) ?? collect())->map($stringRow)->values()->all(),
        ];
        $inverterRow = static fn (PlantElement $inverter): array => [
            'id' => (string) $inverter->id,
            'code' => $inverter->code,
            'name' => $inverter->name,
            'status' => $inverter->status,
            'rated_power_kw' => $inverter->rated_power_kw,
            'mppts' => ($mppts->get($inverter->id) ?? collect())->map($mpptRow)->values()->all(),
        ];
        $cabinRow = static fn (PlantNode $cabin): array => [
            'id' => (string) $cabin->id,
            'code' => $cabin->code,
            'name' => $cabin->name,
            'voltage_kv' => $cabin->voltage_kv,
            'inverters' => ($inverters->get($cabin->id) ?? collect())->map($inverterRow)->values()->all(),
        ];

        $subfields = $nodes->where('node_type', 'subfield')->map(static fn (PlantNode $subfield): array => [
            'id' => (string) $subfield->id,
            'code' => $subfield->code,
            'name' => $subfield->name,
            'inverters' => ($inverters->get($subfield->id) ?? collect())->map($inverterRow)->values()->all(),
            'cabins' => $nodes->where('node_type', 'cabin')->where('parent_id', $subfield->id)->map($cabinRow)->values()->all(),
        ])->values()->all();

        return ['plant_id' => (string) $plant->id, 'subfields' => $subfields, 'live_loss' => $this->liveLoss->forPlant($plant)];
    }

    /**
     * @return array{series: list<array<string, mixed>>, sla: array<string, mixed>}
     */
    public function series(PlantTwin $plant, CarbonImmutable $from, CarbonImmutable $to): array
    {
        $rows = DailyMetric::query()->where('plant_id', $plant->id)->whereNull('inverter_id')
            ->whereDate('metric_date', '>=', $from->toDateString())->whereDate('metric_date', '<=', $to->toDateString())
            ->orderBy('metric_date')->get();

        return [
            'series' => $rows->map(static fn (DailyMetric $row): array => [
                'date' => $row->metric_date->toDateString(),
                'h_poa_kwh_m2' => $row->h_poa_kwh_m2,
                'expected_energy_kwh' => $row->expected_energy_kwh,
                'temperature_corrected_expected_energy_kwh' => $row->temperature_corrected_expected_energy_kwh,
                'actual_ac_energy_kwh' => $row->actual_ac_energy_kwh,
                'performance_ratio_pr' => $row->performance_ratio_pr,
                'temperature_corrected_pr' => $row->temperature_corrected_pr,
                'soiling_loss_index_percent' => $row->soiling_loss_index_percent,
                'contractual_availability_percent' => $row->contractual_availability_percent,
                'dso_curtailment_hours' => $row->dso_curtailment_hours,
                'force_majeure_hours' => $row->force_majeure_hours,
                'lost_production_kwh' => $row->lost_production_kwh,
                'bess_soh_percent' => $row->bess_soh_percent,
            ])->values()->all(),
            'sla' => $this->sla->forPeriod($plant, $from, $to),
        ];
    }

    /**
     * The modules of a plant coloured by their thermal state in the chosen inspection (the latest when none is given).
     *
     * @return array<string, mixed>
     */
    public function thermographyMap(PlantTwin $plant, ?string $inspectionId, ?string $inverterId, ?string $stringId): array
    {
        $inspection = $inspectionId !== null
            ? Inspection::query()->where('plant_id', $plant->id)->find($inspectionId)
            : Inspection::query()->where('plant_id', $plant->id)->orderByDesc('inspected_on')->first();
        $defects = $inspection === null ? collect() : Defect::query()->where('inspection_id', $inspection->id)->get();

        $strings = PlantElement::query()->where('plant_id', $plant->id)->where('element_kind', 'string')->get()->keyBy('id');
        $parents = PlantElement::query()->where('plant_id', $plant->id)->whereIn('element_kind', ['mppt', 'inverter'])->get()->keyBy('id');
        $inverterOf = static function (PlantElement $string) use ($parents): ?string {
            $parent = $string->parent_id === null ? null : $parents->get($string->parent_id);

            return $parent?->element_kind === 'mppt' ? $parent->parent_id : $parent?->id;
        };

        $query = ModuleSerial::query()->where('plant_id', $plant->id)->orderBy('string_id')->orderBy('table_code')->orderBy('row_index')->orderBy('col_index');

        if ($stringId !== null) {
            $query->where('string_id', $stringId);
        } elseif ($inverterId !== null) {
            $query->whereIn('string_id', $strings->filter(static fn (PlantElement $string): bool => $inverterOf($string) === $inverterId)->keys()->all());
        }

        $modules = $query->limit(6000)->get();
        $byModule = $defects->whereNotNull('module_id')->groupBy('module_id');
        $openStrings = $defects->where('defect_type', 'open_string')->pluck('string_id')->filter()->all();
        $counts = ['healthy' => 0, 'hot_spot' => 0, 'bypass_diode' => 0, 'pid_delamination' => 0, 'open_string' => 0];
        $cells = [];

        foreach ($modules as $module) {
            $state = in_array($module->string_id, $openStrings, true) ? 'open_string' : 'healthy';
            $defectId = null;

            foreach ($byModule->get($module->id) ?? [] as $defect) {
                $candidate = self::StateByDefect[$defect->defect_type] ?? 'healthy';

                if (self::StateRank[$candidate] > self::StateRank[$state]) {
                    $state = $candidate;
                    $defectId = (string) $defect->id;
                }
            }

            $counts[$state]++;
            $string = $strings->get($module->string_id);
            $cells[] = [
                'id' => (string) $module->id,
                'string_id' => (string) $module->string_id,
                'string_code' => $string?->code,
                'table_code' => $module->table_code,
                'row_index' => $module->row_index,
                'col_index' => $module->col_index,
                'position' => $module->module_position_number,
                'serial_number' => $module->serial_number,
                'state' => $state,
                'defect_id' => $defectId,
            ];
        }

        return [
            'inspection' => $inspection === null ? null : ['id' => (string) $inspection->id, 'code' => $inspection->code, 'inspected_on' => $inspection->inspected_on->toDateString(), 'standard' => $inspection->standard, 'defects_count' => $inspection->defects_count, 'mapped_count' => $inspection->mapped_count],
            'counts' => $counts,
            'modules' => $cells,
            'truncated' => $modules->count() >= 6000,
        ];
    }

    /**
     * @return array<string, mixed>
     */
    public function defect(Defect $defect): array
    {
        $module = $defect->module_id !== null ? ModuleSerial::query()->find($defect->module_id) : null;
        $workOrder = $defect->work_order_id !== null ? WorkOrder::query()->find($defect->work_order_id) : null;
        $inspection = Inspection::query()->find($defect->inspection_id);

        return [
            'id' => (string) $defect->id,
            'inspection' => $inspection === null ? null : ['id' => (string) $inspection->id, 'code' => $inspection->code, 'inspected_on' => $inspection->inspected_on->toDateString()],
            'location' => $this->followUp->location($defect),
            'defect_type' => $defect->defect_type,
            'severity' => $defect->severity,
            'max_temp_c' => $defect->max_temp_c,
            'delta_t_c' => $defect->delta_t_c,
            'latitude' => $defect->latitude,
            'longitude' => $defect->longitude,
            'thermal_image_url' => $defect->thermal_image_url,
            'rgb_image_url' => $defect->rgb_image_url,
            'is_mapped' => $defect->is_mapped,
            'serial_number' => $defect->serial_number,
            'module' => $module === null ? null : [
                'id' => (string) $module->id,
                'serial_number' => $module->serial_number,
                'manufacturer' => $module->manufacturer,
                'model' => $module->model,
                'flash_test_pmax_wp' => $module->flash_test_pmax_wp,
                'flash_test_voc' => $module->flash_test_voc,
                'flash_test_isc' => $module->flash_test_isc,
                'flash_test_vmpp' => $module->flash_test_vmpp,
                'flash_test_impp' => $module->flash_test_impp,
                'installation_date' => $module->installation_date?->toDateString(),
                'warranty_years' => $module->warranty_years,
                'rma_status' => $module->rma_status,
            ],
            'work_order' => $workOrder === null ? null : ['id' => (string) $workOrder->id, 'code' => $workOrder->code, 'status' => $workOrder->status, 'priority' => $workOrder->priority, 'work_order_type' => $workOrder->work_order_type, 'due_date' => $workOrder->due_date?->toDateString()],
            'rma_status' => $defect->rma_status,
            'rma_dossier' => $defect->rma_dossier,
        ];
    }
}
