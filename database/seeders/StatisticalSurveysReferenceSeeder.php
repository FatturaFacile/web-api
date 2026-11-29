<?php

declare(strict_types=1);

namespace Database\Seeders;

use Database\Seeders\Translations\StatisticalSurveysCatalogTranslations;
use Database\Seeders\Translations\StatisticalSurveysUiFrontendTranslations;
use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\DB;
use Modules\StatisticalSurveys\Domain\Enums\SurveyCode;
use Modules\StatisticalSurveys\Domain\Services\SurveyCatalog;
use Modules\StatisticalSurveys\Models\MappingRule;

/**
 * Global reference data of the official statistical surveys (Mod 360): the system default mapping rules of every mapped questionnaire field, for the Swiss KMU
 * chart of accounts (ch_kmu_pme) and the Italian chart of accounts (it_general_ledger), payroll wage types, sales geography and asset movements, and every
 * text of the STATSURVEY group (enumerations, sections, fields, drill-down columns, plausibility messages and hints, API messages and the UI labels) in
 * it / en / de / fr (the Italian text serves it-CH and it-IT, the German de-CH and the French fr-CH). Idempotent: rows are replaced by their natural key.
 */
final class StatisticalSurveysReferenceSeeder extends GlobalDataSeeder
{
    protected function seedGlobalData(): void
    {
        $this->seedMappingRules();
        $this->seedTexts();
    }

    private function seedMappingRules(): void
    {
        $catalog = new SurveyCatalog;

        foreach (SurveyCode::cases() as $survey) {
            foreach ($catalog->fields($survey) as $field) {
                if ($field->isDerived() || $field->domain === null) {
                    continue;
                }

                MappingRule::query()->updateOrCreate(
                    ['tenant_id' => null, 'survey_code' => $survey->value, 'field_code' => $field->field, 'is_system_default' => true],
                    [
                        'authority' => $survey->authority()->value,
                        'section_code' => $field->section,
                        'source_domain' => $field->domain->value,
                        'source_filter_criteria' => $field->criteria,
                        'aggregation_method' => $field->aggregation->value,
                        'rounding_rule' => $field->rounding->value,
                        'sign_multiplier' => $field->sign,
                    ],
                );
            }
        }
    }

    private function seedTexts(): void
    {
        $now = now();

        foreach (TranslationSeeder::LOCALES as $locale) {
            $texts = StatisticalSurveysCatalogTranslations::all($locale) + StatisticalSurveysUiFrontendTranslations::all($locale);
            $texts = array_filter($texts, static fn (string $key): bool => str_starts_with($key, 'STATSURVEY.'), ARRAY_FILTER_USE_KEY);

            DB::transaction(function () use ($locale, $texts, $now): void {
                DB::table('translations')->whereNull('tenant_id')->where('locale', $locale)->where('group', 'STATSURVEY')->delete();

                $rows = [];

                foreach ($texts as $key => $value) {
                    $rows[] = ['tenant_id' => null, 'locale' => $locale, 'group' => 'STATSURVEY', 'key' => $key, 'value' => $value, 'is_locked' => false, 'created_at' => $now, 'updated_at' => $now];
                }

                foreach (array_chunk($rows, 500) as $chunk) {
                    DB::table('translations')->insert($chunk);
                }
            });

            Cache::forget("translations_global_{$locale}");
        }
    }
}
