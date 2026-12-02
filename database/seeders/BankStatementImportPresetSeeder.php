<?php

declare(strict_types=1);

namespace Database\Seeders;

use Modules\UniversalBankStatementImporter\Domain\Presets\PresetCatalog;
use Modules\UniversalBankStatementImporter\Models\BankImportProfile;
use Modules\UniversalBankStatementImporter\Models\BankRegexRule;

/**
 * Global system presets of the universal bank statement import (Mod 210): the import profiles of Viseca, Cornercard, Swisscard, TWINT Acquiring, Nexi,
 * American Express, PayPal, Stripe, Wise Business and Revolut Business, each with its default fee, invoice reference and customer code rules. The rows
 * have no company (visible to all, read only) and are replaced by their code and name, so the seeder is idempotent. Texts (rule names, descriptions)
 * are translation keys served by the frontend dictionary.
 */
final class BankStatementImportPresetSeeder extends GlobalDataSeeder
{
    protected function seedGlobalData(): void
    {
        $rules = PresetCatalog::rules();

        foreach (PresetCatalog::all() as $preset) {
            $profile = BankImportProfile::query()->updateOrCreate(
                ['tenant_id' => null, 'code' => $preset['code']],
                [
                    'name' => $preset['name'],
                    'description' => null,
                    'provider_type' => $preset['provider_type']->value,
                    'file_format' => $preset['file_format']->value,
                    'is_system_preset' => true,
                    'is_active' => true,
                    'parser_config' => $preset['parser_config'],
                ],
            );

            foreach ($preset['rules'] as $key) {
                $rule = $rules[$key];

                BankRegexRule::query()->updateOrCreate(
                    ['tenant_id' => null, 'bank_import_profile_id' => $profile->id, 'name' => $rule['name']],
                    [
                        'priority' => $rule['priority'],
                        'is_active' => $rule['is_active'],
                        'stop_on_match' => $rule['stop_on_match'],
                        'match_field' => $rule['match_field'],
                        'pattern' => $rule['pattern'],
                        'conditions' => $rule['conditions'],
                        'action_type' => $rule['action_type'],
                        'extraction_group' => $rule['extraction_group'],
                        'booking_template' => $rule['booking_template'],
                        'learned_from_count' => 0,
                        'is_learned' => false,
                    ],
                );
            }
        }
    }
}
