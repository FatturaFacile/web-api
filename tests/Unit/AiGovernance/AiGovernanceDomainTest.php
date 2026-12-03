<?php

declare(strict_types=1);

use Database\Seeders\Translations\AiGovernanceFrontendTranslations;
use Modules\AiGovernance\Domain\Enums\ActionCategory;
use Modules\AiGovernance\Domain\Enums\AuditStatus;
use Modules\AiGovernance\Domain\Enums\DataSensitivityClass;
use Modules\AiGovernance\Domain\Enums\FeatureCode;
use Modules\AiGovernance\Domain\Enums\HitlStatus;
use Modules\AiGovernance\Domain\Enums\LlmProvider;
use Modules\AiGovernance\Domain\Enums\OptOutSubjectType;
use Modules\AiGovernance\Domain\Enums\PiiEntityType;
use Modules\AiGovernance\Domain\Enums\RedactionMode;
use Modules\AiGovernance\Domain\Enums\RegionCode;
use Modules\AiGovernance\Domain\Services\AuditHashChain;
use Modules\AiGovernance\Domain\Services\SovereigntyRule;

const AIG_LOCALES = ['it', 'en', 'de', 'fr'];

test('confidential and restricted data require a sovereign route', function (): void {
    expect(DataSensitivityClass::PUBLIC->requiresSovereignRoute())->toBeFalse()->and(DataSensitivityClass::INTERNAL->requiresSovereignRoute())->toBeFalse()
        ->and(DataSensitivityClass::CONFIDENTIAL->requiresSovereignRoute())->toBeTrue()->and(DataSensitivityClass::RESTRICTED_HR_HEALTH_LEGAL->requiresSovereignRoute())->toBeTrue()
        ->and(DataSensitivityClass::highest(DataSensitivityClass::PUBLIC, DataSensitivityClass::CONFIDENTIAL))->toBe(DataSensitivityClass::CONFIDENTIAL);
});

test('the sovereignty rule matrix', function (): void {
    $restricted = DataSensitivityClass::RESTRICTED_HR_HEALTH_LEGAL;

    // On-premise always passes.
    expect(SovereigntyRule::allows($restricted, true, RegionCode::CH, false))->toBeTrue()
        // Swiss or EU cloud only with zero data retention.
        ->and(SovereigntyRule::allows($restricted, false, RegionCode::CH, true))->toBeTrue()
        ->and(SovereigntyRule::allows($restricted, false, RegionCode::EU, true))->toBeTrue()
        ->and(SovereigntyRule::allows($restricted, false, RegionCode::CH, false))->toBeFalse()
        ->and(SovereigntyRule::allows($restricted, false, RegionCode::US, true, ['CH', 'EU', 'GLOBAL']))->toBeFalse()
        // Internal data: the regions of the tenant decide.
        ->and(SovereigntyRule::allows(DataSensitivityClass::INTERNAL, false, RegionCode::US, true))->toBeFalse()
        ->and(SovereigntyRule::allows(DataSensitivityClass::INTERNAL, false, RegionCode::US, true, ['CH', 'GLOBAL']))->toBeTrue()
        ->and(SovereigntyRule::allows(DataSensitivityClass::INTERNAL, false, RegionCode::EU, false, ['CH']))->toBeFalse()
        // Enforced zero data retention.
        ->and(SovereigntyRule::allows(DataSensitivityClass::PUBLIC, false, RegionCode::CH, false, ['CH'], true))->toBeFalse()
        ->and(SovereigntyRule::allows(DataSensitivityClass::PUBLIC, false, RegionCode::CH, true, ['CH'], true))->toBeTrue();
});

test('the local providers are the on-premise ones and every provider has a default region', function (): void {
    expect(LlmProvider::OLLAMA->isLocal())->toBeTrue()->and(LlmProvider::VLLM->isLocal())->toBeTrue()->and(LlmProvider::AZURE_OPENAI_CH_NORTH->isLocal())->toBeFalse()
        ->and(LlmProvider::OPENAI_ZDR->defaultRegion())->toBe(RegionCode::US)->and(LlmProvider::AZURE_OPENAI_CH_NORTH->defaultRegion())->toBe(RegionCode::CH);
});

test('the hash of a record depends on its content and on the previous hash only', function (): void {
    $record = ['tenant_id' => 't', 'chain_sequence' => 1, 'correlation_id' => 'c', 'feature_code' => 'ocr', 'pii_entity_types_summary' => ['PER' => 1, 'IBAN' => 2], 'requires_hitl' => false, 'status' => 'completed'];
    $hash = AuditHashChain::hash($record, AuditHashChain::GENESIS);

    expect($hash)->toMatch('/^[a-f0-9]{64}$/')
        ->and(AuditHashChain::hash($record, AuditHashChain::GENESIS))->toBe($hash)
        // The key order of the summary does not matter, the review status is outside the hash.
        ->and(AuditHashChain::hash(['pii_entity_types_summary' => ['IBAN' => 2, 'PER' => 1], 'status' => 'hitl_approved'] + $record, AuditHashChain::GENESIS))->toBe($hash)
        ->and(AuditHashChain::hash(['correlation_id' => 'other'] + $record, AuditHashChain::GENESIS))->not->toBe($hash)
        ->and(AuditHashChain::hash($record, str_repeat('a', 64)))->not->toBe($hash);
});

test('every enumeration value of the screens has a label in the four languages', function (): void {
    $enums = [
        'SENSITIVITY' => DataSensitivityClass::class, 'FEATURE' => FeatureCode::class, 'PROVIDER' => LlmProvider::class, 'REGION' => RegionCode::class,
        'MODE' => RedactionMode::class, 'ACTION' => ActionCategory::class, 'STATUS' => AuditStatus::class, 'HITL' => HitlStatus::class,
        'SUBJECT' => OptOutSubjectType::class, 'PII' => PiiEntityType::class,
    ];

    foreach (AIG_LOCALES as $locale) {
        $texts = AiGovernanceFrontendTranslations::all($locale);
        $missing = [];

        foreach ($enums as $prefix => $enum) {
            foreach ($enum::values() as $value) {
                if (trim($texts['AI_GOV.'.$prefix.'_'.strtoupper($value)] ?? '') === '') {
                    $missing[] = $prefix.'_'.strtoupper($value);
                }
            }
        }

        foreach (['USER', 'DEPARTMENT', 'FEATURE', 'TENANT'] as $level) {
            if (trim($texts['AI_GOV.LEVEL_'.$level] ?? '') === '') {
                $missing[] = 'LEVEL_'.$level;
            }
        }

        if (trim($texts['AI_GOV.FEATURE_ALL'] ?? '') === '' || trim($texts['AI_GOV.REGION_GLOBAL'] ?? '') === '') {
            $missing[] = 'FEATURE_ALL/REGION_GLOBAL';
        }

        expect($missing)->toBe([], "Labels missing in {$locale}");
    }
});

test('the interface texts exist in the four languages with the same placeholders', function (): void {
    $definitions = AiGovernanceFrontendTranslations::definitions();

    expect($definitions)->not->toBeEmpty();

    foreach ($definitions as $key => $tuple) {
        expect($tuple)->toHaveCount(4, $key);
        $placeholders = [];

        foreach ($tuple as $text) {
            expect(trim($text))->not->toBe('', $key);
            preg_match_all('/\{(\w+)\}/', $text, $found);
            sort($found[1]);
            $placeholders[] = implode(',', $found[1]);
        }

        expect(array_unique($placeholders))->toHaveCount(1, $key);
    }
});

test('the backend dictionaries have the same keys in the four languages', function (): void {
    $keys = static fn (string $locale): array => array_map(
        static fn (string $key): string => $key,
        array_keys(Illuminate\Support\Arr::dot(require dirname(__DIR__, 3)."/lang/{$locale}/ai_governance.php")),
    );
    $reference = $keys('en');

    foreach (['it', 'de', 'fr'] as $locale) {
        expect($keys($locale))->toBe($reference, $locale);
    }

    expect($reference)->toContain('errors.no_sovereign_route.title', 'messages.policy_saved');
});
