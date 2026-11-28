<?php

declare(strict_types=1);

namespace Database\Seeders;

use Modules\ElectronicsRepair\Models\TacModel;

/**
 * Global reference data of the repair shops (Mod 396): a starter catalogue of Type Allocation Codes (the 8 leading digits of an IMEI) that
 * resolves the brand and the model at the counter. These are SAMPLE mappings to demonstrate the lookup: the shop adds and corrects the codes
 * of the models it really sees (POST api/v1/erepair/tacs), and a code of the shop always wins over this catalogue. Names of enumerations,
 * checklist points, statuses, waivers and notification texts are served by the frontend dictionary (ElectronicsRepairFrontendTranslations) and
 * the backend dictionary (lang/*\/erepair.php), never stored here. Idempotent: running it again updates the rows by their natural key.
 */
final class ElectronicsRepairReferenceSeeder extends GlobalDataSeeder
{
    /** @var list<array{0: string, 1: string, 2: string, 3: string}> */
    private const array SAMPLE_TACS = [
        ['35332510', 'Apple', 'iPhone 13', 'SMARTPHONE'],
        ['35390311', 'Apple', 'iPhone 14', 'SMARTPHONE'],
        ['35682711', 'Apple', 'iPhone 15 Pro', 'SMARTPHONE'],
        ['35847610', 'Apple', 'iPhone 12', 'SMARTPHONE'],
        ['35411210', 'Samsung', 'Galaxy S23', 'SMARTPHONE'],
        ['35721012', 'Samsung', 'Galaxy S24', 'SMARTPHONE'],
        ['35295710', 'Samsung', 'Galaxy A54', 'SMARTPHONE'],
        ['86428306', 'Xiaomi', 'Redmi Note 12', 'SMARTPHONE'],
        ['86701904', 'Xiaomi', '13T', 'SMARTPHONE'],
        ['35913511', 'Google', 'Pixel 8', 'SMARTPHONE'],
        ['86549406', 'Huawei', 'P30 Lite', 'SMARTPHONE'],
        ['35116311', 'Apple', 'iPad (10th generation) Cellular', 'TABLET'],
    ];

    protected function seedGlobalData(): void
    {
        foreach (self::SAMPLE_TACS as [$tac, $brand, $model, $type]) {
            TacModel::query()->updateOrCreate(
                ['tenant_id' => null, 'tac' => $tac],
                ['brand' => $brand, 'model' => $model, 'device_type' => $type],
            );
        }
    }
}
