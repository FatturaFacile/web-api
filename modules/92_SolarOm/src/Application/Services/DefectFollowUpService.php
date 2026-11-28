<?php

declare(strict_types=1);

namespace Modules\SolarOm\Application\Services;

use Carbon\CarbonImmutable;
use Illuminate\Support\Str;
use Modules\SolarOm\Domain\Enums\DefectType;
use Modules\SolarOm\Domain\Enums\IecClass;
use Modules\SolarOm\Domain\Services\ThermographyClassifier;
use Modules\SolarOm\Exceptions\SolarOmException;
use Modules\SolarOm\Models\Defect;
use Modules\SolarOm\Models\Inspection;
use Modules\SolarOm\Models\ModuleSerial;
use Modules\SolarOm\Models\PlantElement;
use Modules\SolarOm\Models\PlantNode;
use Modules\SolarOm\Models\PlantTwin;
use Modules\SolarOm\Models\WorkOrder;

/**
 * What follows a mapped thermal anomaly: the field work order and the manufacturer warranty (RMA) dossier.
 */
final class DefectFollowUpService
{
    public function __construct(private readonly ThermographyClassifier $classifier) {}

    public function openWorkOrder(Defect $defect, PlantTwin $plant, ?string $userId): WorkOrder
    {
        $type = DefectType::from($defect->defect_type);
        $class = IecClass::from($defect->severity);
        $location = $this->locationLabel($defect);
        $workOrder = WorkOrder::query()->create([
            'plant_id' => $plant->id,
            'code' => 'WO-'.Str::upper(Str::random(8)),
            'work_order_type' => $this->classifier->workOrderType($type)->value,
            'priority' => $this->classifier->priority($class, $type)->value,
            'status' => 'open',
            'title' => __('solar_om.work_order.title', ['type' => __('solar_om.defect_type.'.$type->value), 'location' => $location]),
            'description' => __('solar_om.work_order.description', ['class' => __('solar_om.iec_class.'.$class->value), 'delta_t' => (string) ($defect->delta_t_c ?? '-'), 'plant' => $plant->code]),
            'defect_id' => $defect->id,
            'module_id' => $defect->module_id,
            'string_id' => $defect->string_id,
            'due_date' => CarbonImmutable::today()->addDays($class === IecClass::IecClass3 ? 7 : 30)->toDateString(),
            'created_by' => $userId,
        ]);
        $defect->update(['work_order_id' => $workOrder->id]);

        return $workOrder;
    }

    /**
     * Compiles the manufacturer warranty dossier of a mapped defect and marks the module and the defect as RMA draft.
     *
     * @return array<string, mixed>
     *
     * @throws SolarOmException defect_not_mapped, defect_not_claimable, module_out_of_warranty
     */
    public function prepareRma(Defect $defect, PlantTwin $plant, ?Inspection $inspection = null): array
    {
        $module = $defect->module_id !== null ? ModuleSerial::query()->find($defect->module_id) : null;

        if ($module === null) {
            throw SolarOmException::because('defect_not_mapped');
        }

        $type = DefectType::from($defect->defect_type);

        if (! $this->classifier->isWarrantyClaimable($type)) {
            throw SolarOmException::because('defect_not_claimable', ['type' => $type->value]);
        }

        $inspection ??= Inspection::query()->find($defect->inspection_id);
        $asOf = CarbonImmutable::today();
        $age = $this->classifier->ageYears($module->installation_date === null ? null : CarbonImmutable::parse($module->installation_date), $asOf);
        $warrantyYears = (int) $module->warranty_years;

        if ($age > $warrantyYears) {
            throw SolarOmException::because('module_out_of_warranty', ['age' => $age, 'warranty' => $warrantyYears]);
        }

        $nameplate = $module->flash_test_pmax_wp;
        $dossier = [
            'reference' => 'RMA-'.$plant->code.'-'.$module->serial_number,
            'generated_at' => now()->toIso8601String(),
            'plant' => ['code' => $plant->code, 'name' => $plant->name, 'country' => $plant->country],
            'location' => $this->location($defect),
            'module' => [
                'serial_number' => $module->serial_number,
                'manufacturer' => $module->manufacturer,
                'model' => $module->model,
                'installation_date' => $module->installation_date?->toDateString(),
                'warranty_years' => $warrantyYears,
                'age_years' => $age,
                'warranty_years_remaining' => round(max(0.0, $warrantyYears - $age), 2),
            ],
            'factory_flash_test' => [
                'pmax_wp' => $nameplate,
                'voc' => $module->flash_test_voc,
                'isc' => $module->flash_test_isc,
                'vmpp' => $module->flash_test_vmpp,
                'impp' => $module->flash_test_impp,
            ],
            'linear_degradation_claim' => [
                'guaranteed_pmax_wp' => $nameplate === null ? null : $this->classifier->guaranteedPmaxWp($nameplate, $age, $warrantyYears),
                'basis' => 'linear_degradation_warranty',
            ],
            'defect' => [
                'type' => $type->value,
                'iec_class' => $defect->severity,
                'max_temp_c' => $defect->max_temp_c,
                'delta_t_c' => $defect->delta_t_c,
                'thermal_image_url' => $defect->thermal_image_url,
                'rgb_image_url' => $defect->rgb_image_url,
                'inspection_code' => $inspection?->code,
                'inspected_on' => $inspection?->inspected_on?->toDateString(),
                'standard' => $inspection?->standard,
                'latitude' => $defect->latitude,
                'longitude' => $defect->longitude,
            ],
            'work_order_id' => $defect->work_order_id,
            'attachments' => ['thermal_image', 'rgb_image', 'flash_test_report', 'inspection_report'],
        ];

        $defect->update(['rma_status' => 'draft', 'rma_dossier' => $dossier, 'rma_generated_at' => now()]);
        $module->update(['rma_status' => 'draft']);

        return $dossier;
    }

    /**
     * @return array{subfield: string|null, inverter: string|null, string: string|null, table: string|null, module_position: int|null}
     */
    public function location(Defect $defect): array
    {
        $string = $defect->string_id !== null ? PlantElement::query()->find($defect->string_id) : null;
        $inverter = $defect->inverter_id !== null ? PlantElement::query()->find($defect->inverter_id) : null;
        $subfield = $defect->subfield_id !== null ? PlantNode::query()->find($defect->subfield_id) : null;

        return [
            'subfield' => $subfield?->code,
            'inverter' => $inverter?->code,
            'string' => $string?->code,
            'table' => $defect->table_code,
            'module_position' => $defect->module_position_number,
        ];
    }

    public function locationLabel(Defect $defect): string
    {
        $location = $this->location($defect);

        return implode(' — ', array_filter([$location['inverter'], $location['string'], $location['table'], $location['module_position'] === null ? null : '#'.$location['module_position']], static fn (?string $part): bool => $part !== null && $part !== ''));
    }
}
