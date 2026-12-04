<?php

declare(strict_types=1);

namespace Database\Seeders;

use Modules\SupplierMaster\Models\EsgQuestion;
use Modules\SupplierMaster\Models\EsgQuestionnaire;

/**
 * Global default qualification questionnaire of the supplier master (Mod 043): weighted environmental (E), social (S),
 * governance (G) and operational / financial compliance (C) questions. The labels are translation keys
 * (`supplier_master.esg.*`, seeder SupplierMasterFrontendTranslations); the rows have no company and are replaced by
 * their code, so the seeder is idempotent.
 */
final class SupplierMasterReferenceSeeder extends GlobalDataSeeder
{
    private const array Levels = [['value' => 'none', 'score' => 0], ['value' => 'partial', 'score' => 50], ['value' => 'full', 'score' => 100]];

    /**
     * @return list<array{code: string, pillar: string, type: string, weight: float, evidence?: bool, required?: bool, options?: list<array{value: string, score: int}>, numeric?: array{min: int, max: int, higher_is_better: bool}}>
     */
    public static function questions(): array
    {
        return [
            ['code' => 'e_iso14001', 'pillar' => 'E', 'type' => 'boolean', 'weight' => 2, 'evidence' => true],
            ['code' => 'e_energy_policy', 'pillar' => 'E', 'type' => 'single_choice', 'weight' => 1.5, 'options' => self::Levels],
            ['code' => 'e_waste_recycling_rate', 'pillar' => 'E', 'type' => 'numeric', 'weight' => 1, 'numeric' => ['min' => 0, 'max' => 100, 'higher_is_better' => true], 'required' => false],
            ['code' => 'e_carbon_reporting', 'pillar' => 'E', 'type' => 'boolean', 'weight' => 1, 'required' => false],

            ['code' => 's_code_of_conduct', 'pillar' => 'S', 'type' => 'boolean', 'weight' => 1.5, 'evidence' => true],
            ['code' => 's_iso45001', 'pillar' => 'S', 'type' => 'boolean', 'weight' => 2, 'evidence' => true],
            ['code' => 's_accident_rate', 'pillar' => 'S', 'type' => 'numeric', 'weight' => 1, 'numeric' => ['min' => 0, 'max' => 20, 'higher_is_better' => false], 'required' => false],
            ['code' => 's_fair_wages', 'pillar' => 'S', 'type' => 'single_choice', 'weight' => 1.5, 'options' => self::Levels],
            ['code' => 's_forced_labour_policy', 'pillar' => 'S', 'type' => 'boolean', 'weight' => 2],

            ['code' => 'g_anti_corruption', 'pillar' => 'G', 'type' => 'boolean', 'weight' => 2],
            ['code' => 'g_data_protection', 'pillar' => 'G', 'type' => 'boolean', 'weight' => 1.5],
            ['code' => 'g_ownership_transparency', 'pillar' => 'G', 'type' => 'single_choice', 'weight' => 1, 'options' => [['value' => 'opaque', 'score' => 0], ['value' => 'known_owners', 'score' => 70], ['value' => 'public_register', 'score' => 100]]],
            ['code' => 'g_whistleblowing', 'pillar' => 'G', 'type' => 'boolean', 'weight' => 1, 'required' => false],

            ['code' => 'c_tax_compliance', 'pillar' => 'C', 'type' => 'file', 'weight' => 2, 'evidence' => true],
            ['code' => 'c_social_security', 'pillar' => 'C', 'type' => 'boolean', 'weight' => 2],
            ['code' => 'c_insurance', 'pillar' => 'C', 'type' => 'boolean', 'weight' => 1.5, 'evidence' => true],
            ['code' => 'c_financial_stability', 'pillar' => 'C', 'type' => 'single_choice', 'weight' => 1.5, 'options' => [['value' => 'unstable', 'score' => 0], ['value' => 'stable', 'score' => 70], ['value' => 'strong', 'score' => 100]]],
            ['code' => 'c_subcontractor_vetting', 'pillar' => 'C', 'type' => 'multiple_choice', 'weight' => 1, 'required' => false, 'options' => [['value' => 'audit', 'score' => 40], ['value' => 'contract_clauses', 'score' => 30], ['value' => 'certifications', 'score' => 30]]],
        ];
    }

    protected function seedGlobalData(): void
    {
        $questionnaire = EsgQuestionnaire::query()->updateOrCreate(
            ['tenant_id' => null, 'code' => 'supplier_qualification', 'version' => 1],
            ['title_key' => 'supplier_master.esg.questionnaire.supplier_qualification', 'is_active' => true],
        );

        foreach (self::questions() as $index => $question) {
            EsgQuestion::query()->updateOrCreate(
                ['tenant_id' => null, 'questionnaire_id' => $questionnaire->id, 'code' => $question['code']],
                [
                    'pillar' => $question['pillar'],
                    'question_type' => $question['type'],
                    'weight' => $question['weight'],
                    'is_required' => $question['required'] ?? true,
                    'requires_evidence' => $question['evidence'] ?? false,
                    'options' => $question['options'] ?? null,
                    'numeric_rules' => $question['numeric'] ?? null,
                    'sort_order' => $index + 1,
                    'label_key' => 'supplier_master.esg.question.'.$question['code'],
                ],
            );
        }
    }
}
