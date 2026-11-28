<?php

declare(strict_types=1);

namespace Modules\SolarOm\Application\Handlers;

use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\SolarOm\Application\Commands\ImportDroneThermographyAndCreateModuleReplacementOrdersCommand;
use Modules\SolarOm\Application\Services\DefectFollowUpService;
use Modules\SolarOm\Domain\Enums\DefectType;
use Modules\SolarOm\Domain\Services\ThermographyClassifier;
use Modules\SolarOm\Exceptions\SolarOmException;
use Modules\SolarOm\Models\Defect;
use Modules\SolarOm\Models\Inspection;
use Modules\SolarOm\Models\ModuleSerial;
use Modules\SolarOm\Models\PlantElement;
use Modules\SolarOm\Models\PlantTwin;

/**
 * Maps each anomaly of a drone inspection on its exact place of the digital twin (subfield, inverter, string, table, module
 * with serial number and flash test), classifies it by IEC class, opens the field work order of the class 2 and 3 anomalies
 * and compiles the manufacturer warranty dossier of the module defects still under warranty. An anomaly that cannot be
 * mapped is kept (unmapped) so that it is not lost.
 */
final class ImportDroneThermographyAndCreateModuleReplacementOrdersHandler
{
    public function __construct(
        private readonly ThermographyClassifier $classifier,
        private readonly DefectFollowUpService $followUp,
    ) {}

    /**
     * @return array{inspection_id: string, defects: int, mapped: int, unmapped: int, work_orders: int, rma_dossiers: int, by_class: array<string, int>}
     *
     * @throws SolarOmException plant_not_found
     */
    public function handle(ImportDroneThermographyAndCreateModuleReplacementOrdersCommand $command): array
    {
        $plant = PlantTwin::query()->find($command->plantId) ?? throw SolarOmException::because('plant_not_found', [], 404);

        return DB::transaction(function () use ($plant, $command): array {
            $meta = $command->inspection;
            $inspectedOn = CarbonImmutable::parse((string) ($meta['inspected_on'] ?? now()->toDateString()));
            $inspection = Inspection::query()->create([
                'plant_id' => $plant->id,
                'code' => (string) ($meta['code'] ?? 'THM-'.$plant->code.'-'.$inspectedOn->format('Ymd').'-'.Str::upper(Str::random(3))),
                'inspected_on' => $inspectedOn->toDateString(),
                'standard' => (string) ($meta['standard'] ?? 'CEI EN 62446-3'),
                'operator' => $meta['operator'] ?? null,
                'drone_model' => $meta['drone_model'] ?? null,
                'report_reference' => $meta['report_reference'] ?? null,
                'created_by' => $command->userId,
            ]);

            $mapped = 0;
            $workOrders = 0;
            $dossiers = 0;
            $byClass = ['iec_class_1' => 0, 'iec_class_2' => 0, 'iec_class_3' => 0];
            $byType = [];

            foreach ($command->defects as $row) {
                $type = DefectType::from((string) $row['defect_type']);
                $deltaT = isset($row['delta_t_c']) ? (float) $row['delta_t_c'] : null;
                $class = $this->classifier->severity($type, $deltaT);
                $place = $this->locate($plant, $row);
                $defect = Defect::query()->create([
                    'inspection_id' => $inspection->id,
                    'plant_id' => $plant->id,
                    'subfield_id' => $place['subfield_id'],
                    'inverter_id' => $place['inverter_id'],
                    'string_id' => $place['string_id'],
                    'module_id' => $place['module']?->id,
                    'table_code' => $row['table_code'] ?? $place['module']?->table_code,
                    'module_position_number' => $row['module_position_number'] ?? $place['module']?->module_position_number,
                    'serial_number' => $row['serial_number'] ?? $place['module']?->serial_number,
                    'defect_type' => $type->value,
                    'max_temp_c' => $row['max_temp_c'] ?? null,
                    'delta_t_c' => $deltaT,
                    'severity' => $class->value,
                    'latitude' => $row['latitude'] ?? null,
                    'longitude' => $row['longitude'] ?? null,
                    'thermal_image_url' => $row['thermal_image_url'] ?? null,
                    'rgb_image_url' => $row['rgb_image_url'] ?? null,
                    'is_mapped' => $place['module'] !== null,
                    'created_by' => $command->userId,
                ]);

                $mapped += $place['module'] !== null ? 1 : 0;
                $byClass[$class->value]++;
                $byType[$type->value] = ($byType[$type->value] ?? 0) + 1;

                if ($this->classifier->needsWorkOrder($class)) {
                    $this->followUp->openWorkOrder($defect, $plant, $command->userId);
                    $workOrders++;

                    if ($place['module'] !== null && $this->classifier->isWarrantyClaimable($type) && $this->underWarranty($place['module'])) {
                        $this->followUp->prepareRma($defect->refresh(), $plant, $inspection);
                        $dossiers++;
                    }
                }
            }

            $total = count($command->defects);
            $inspection->update(['defects_count' => $total, 'mapped_count' => $mapped, 'work_orders_count' => $workOrders, 'summary' => ['by_class' => $byClass, 'by_type' => $byType]]);

            return [
                'inspection_id' => (string) $inspection->id,
                'defects' => $total,
                'mapped' => $mapped,
                'unmapped' => $total - $mapped,
                'work_orders' => $workOrders,
                'rma_dossiers' => $dossiers,
                'by_class' => $byClass,
            ];
        });
    }

    /**
     * The twin location of a reported anomaly: by serial number, else by string code + table + module position.
     *
     * @param  array<string, mixed>  $row
     * @return array{module: ModuleSerial|null, string_id: string|null, inverter_id: string|null, subfield_id: string|null}
     */
    private function locate(PlantTwin $plant, array $row): array
    {
        $module = null;
        $string = null;

        if (! empty($row['serial_number'])) {
            $module = ModuleSerial::query()->where('plant_id', $plant->id)->where('serial_number', (string) $row['serial_number'])->first();
        }

        if (! empty($row['string_code'])) {
            $string = PlantElement::query()->where('plant_id', $plant->id)->where('element_kind', 'string')->where('code', (string) $row['string_code'])->first();
        }

        if ($module === null && $string !== null && ! empty($row['table_code']) && isset($row['module_position_number'])) {
            $module = ModuleSerial::query()->where('string_id', $string->id)->where('table_code', (string) $row['table_code'])->where('module_position_number', (int) $row['module_position_number'])->first();
        }

        if ($string === null && $module !== null) {
            $string = PlantElement::query()->find($module->string_id);
        }

        $inverter = null;

        if ($string !== null && $string->parent_id !== null) {
            $parent = PlantElement::query()->find($string->parent_id);
            $inverter = $parent !== null && $parent->element_kind === 'mppt' && $parent->parent_id !== null ? PlantElement::query()->find($parent->parent_id) : ($parent !== null && $parent->element_kind === 'inverter' ? $parent : null);
        }

        return [
            'module' => $module,
            'string_id' => $string === null ? null : (string) $string->id,
            'inverter_id' => $inverter === null ? null : (string) $inverter->id,
            'subfield_id' => $inverter !== null ? $inverter->node_id : ($string !== null ? $string->node_id : null),
        ];
    }

    private function underWarranty(ModuleSerial $module): bool
    {
        $age = $this->classifier->ageYears($module->installation_date === null ? null : CarbonImmutable::parse($module->installation_date), CarbonImmutable::today());

        return $age <= (int) $module->warranty_years;
    }
}
