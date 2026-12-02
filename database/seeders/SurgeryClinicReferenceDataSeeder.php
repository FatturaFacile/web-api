<?php

declare(strict_types=1);

namespace Database\Seeders;

use Database\Seeders\Translations\SurgeryClinicReferenceData;
use Modules\OutpatientSurgeryClinic\Models\ClinicPayerConvention;
use Modules\OutpatientSurgeryClinic\Models\ClinicTariffCode;
use Modules\OutpatientSurgeryClinic\Models\WhoChecklistTemplateItem;

/**
 * Global reference data of the outpatient surgery clinic (Mod 309): the items of the WHO Surgical Safety Checklist (Sign-In, Time-Out, Sign-Out), the sample
 * tariff codes (TARMED, TARDOC, SwissDRG, Italian nomenclature) and the insurance conventions (LAMal, LAINF, LCA, FASI, FASDAC, UniSalute, Previmedical).
 * The rows have no company (visible to all) and are replaced by their natural key, so the seeder is idempotent. The texts are in the dictionary seeder.
 */
final class SurgeryClinicReferenceDataSeeder extends GlobalDataSeeder
{
    protected function seedGlobalData(): void
    {
        foreach (SurgeryClinicReferenceData::checklistItems() as $phase => $items) {
            $order = 0;

            foreach ($items as $key => [$mandatory]) {
                WhoChecklistTemplateItem::query()->updateOrCreate(
                    ['tenant_id' => null, 'phase' => $phase, 'item_key' => $key],
                    ['is_mandatory' => $mandatory, 'sort_order' => ++$order],
                );
            }
        }

        foreach (SurgeryClinicReferenceData::tariffs() as [$system, $code, $points, $fixed]) {
            ClinicTariffCode::query()->updateOrCreate(
                ['tenant_id' => null, 'system' => $system, 'code' => $code],
                ['label_key' => SurgeryClinicReferenceData::tariffKey($system, $code), 'points' => $points, 'fixed_amount' => $fixed],
            );
        }

        foreach (SurgeryClinicReferenceData::conventions() as $code => [$type, $jurisdiction, $coverage, $deductible, $copay, $ceiling, $name]) {
            ClinicPayerConvention::query()->updateOrCreate(
                ['tenant_id' => null, 'code' => $code],
                ['name' => $name, 'payer_type' => $type, 'jurisdiction' => $jurisdiction, 'coverage_percent' => $coverage, 'deductible_amount' => $deductible, 'copay_percent' => $copay, 'ceiling_amount' => $ceiling, 'is_active' => true],
            );
        }
    }
}
