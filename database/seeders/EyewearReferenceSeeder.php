<?php

declare(strict_types=1);

namespace Database\Seeders;

use Modules\EyewearManufacturing\Models\PopDisplayRule;

/**
 * Global reference data of the eyewear vertical (Mod 378): the standard POP display rules of the B2B optical orders (couvette counter
 * display, window display, branded cases). The names of the display types, classifications, stages, lenses, statuses and the documents are
 * served by the frontend dictionary (EyewearFrontendTranslations) and the backend dictionary (lang/*\/eyewear.php), never stored here.
 * A company may add its own rules, or override a standard one with the same code. Idempotent: running it again updates the rows by their code.
 */
final class EyewearReferenceSeeder extends GlobalDataSeeder
{
    /**
     * @var list<array{code: string, display_type: string, min_quantity: int, min_amount: float|null, min_distinct_models: int|null, free_units: int}>
     */
    public const array POP_RULES = [
        ['code' => 'COUVETTE_STANDARD', 'display_type' => 'COUVETTE', 'min_quantity' => 12, 'min_amount' => null, 'min_distinct_models' => null, 'free_units' => 1],
        ['code' => 'WINDOW_DISPLAY_STANDARD', 'display_type' => 'WINDOW_DISPLAY', 'min_quantity' => 36, 'min_amount' => 3000.0, 'min_distinct_models' => 3, 'free_units' => 1],
        ['code' => 'BRANDED_CASE_STANDARD', 'display_type' => 'BRANDED_CASE', 'min_quantity' => 6, 'min_amount' => null, 'min_distinct_models' => null, 'free_units' => 6],
    ];

    protected function seedGlobalData(): void
    {
        foreach (self::POP_RULES as $rule) {
            PopDisplayRule::query()->updateOrCreate(
                ['tenant_id' => null, 'code' => $rule['code']],
                ['display_type' => $rule['display_type'], 'min_quantity' => $rule['min_quantity'], 'min_amount' => $rule['min_amount'], 'min_distinct_models' => $rule['min_distinct_models'], 'free_units' => $rule['free_units'], 'is_active' => true],
            );
        }
    }
}
