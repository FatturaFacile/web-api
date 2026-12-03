<?php

declare(strict_types=1);

namespace Database\Seeders;

use Illuminate\Database\Seeder;
use Modules\QualityInspection\Models\QiCheckParameter;
use Modules\QualityInspection\Models\QiControlPlan;

/**
 * Reference control plan templates of the quality inspection module (Mod 066): ISO 9001 style plans for goods receipt (ISO 2859-1 AQL),
 * in-process (every unit) and pre-shipment (periodic) checks. They are global (no company), inactive and read-only: a company copies one
 * into its own plan and assigns it to a product or a category.
 */
final class QualityInspectionReferenceSeeder extends Seeder
{
    public function run(): void
    {
        foreach ($this->templates() as $template) {
            $exists = QiControlPlan::withoutGlobalScopes()->whereNull('tenant_id')->where('code', $template['code'])->exists();

            if ($exists) {
                continue;
            }

            $parameters = $template['parameters'];
            unset($template['parameters']);

            $plan = QiControlPlan::withoutGlobalScopes()->create($template + ['tenant_id' => null, 'version' => 1, 'is_active' => false, 'is_mandatory' => true, 'inspection_level' => 'II']);

            foreach ($parameters as $index => $parameter) {
                QiCheckParameter::withoutGlobalScopes()->create($parameter + ['tenant_id' => null, 'control_plan_id' => $plan->id, 'sequence' => $index + 1, 'is_critical' => false]);
            }
        }
    }

    /**
     * @return list<array<string, mixed>>
     */
    private function templates(): array
    {
        return [
            [
                'code' => 'TPL-INBOUND-AQL',
                'name' => 'Template: incoming goods, ISO 2859-1 AQL 1.0',
                'trigger_stage' => 'inbound_goods_receipt',
                'sampling_method' => 'iso2859_aql',
                'aql' => 1.0,
                'instructions' => 'Sample the lot with the single sampling plan of ISO 2859-1, normal inspection, level II; reject the lot above the acceptance number.',
                'parameters' => [
                    ['name' => 'Packaging and labelling', 'check_type' => 'pass_fail_visual'],
                    ['name' => 'Main dimension', 'check_type' => 'quantitative_measurement', 'nominal_value' => 10, 'lower_limit' => 9.9, 'upper_limit' => 10.1, 'unit' => 'mm', 'is_critical' => true, 'instrument_type' => 'Caliper'],
                    ['name' => 'Supplier certificate', 'check_type' => 'document_upload'],
                ],
            ],
            [
                'code' => 'TPL-INPROCESS-100',
                'name' => 'Template: in-process check, every unit',
                'trigger_stage' => 'in_process_routing_operation',
                'sampling_method' => 'every_unit',
                'instructions' => 'Check every unit at the end of the operation and record the measured value.',
                'parameters' => [
                    ['name' => 'Torque', 'check_type' => 'quantitative_measurement', 'nominal_value' => 25, 'lower_limit' => 23, 'upper_limit' => 27, 'unit' => 'Nm', 'is_critical' => true, 'instrument_type' => 'Torque wrench'],
                    ['name' => 'Surface aspect', 'check_type' => 'photo_evidence'],
                ],
            ],
            [
                'code' => 'TPL-PRESHIP-PERIODIC',
                'name' => 'Template: pre-shipment check, one unit every 10',
                'trigger_stage' => 'pre_shipment',
                'sampling_method' => 'periodic_every_n',
                'sampling_every_n' => 10,
                'instructions' => 'Open one packed unit every ten and compare it with the order.',
                'parameters' => [
                    ['name' => 'Quantity and variant match the order', 'check_type' => 'pass_fail_visual', 'is_critical' => true],
                    ['name' => 'Packing condition', 'check_type' => 'photo_evidence'],
                ],
            ],
        ];
    }
}
