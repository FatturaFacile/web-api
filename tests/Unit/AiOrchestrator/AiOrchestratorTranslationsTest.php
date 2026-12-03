<?php

declare(strict_types=1);

use Database\Seeders\Translations\AiOrchestratorUiFrontendTranslations;
use Illuminate\Support\Arr;
use Modules\AiOrchestrator\Domain\Enums\AiProvider;
use Modules\AiOrchestrator\Domain\Enums\DataResidencyMode;
use Modules\AiOrchestrator\Domain\Enums\InvocationStatus;
use Modules\AiOrchestrator\Domain\Enums\TaskCapability;

/**
 * Every label of the AI control plane lives in the translation seeders and the lang files, in the four locales.
 */
test('every console key has a text in the four locales and the same placeholders in each', function (): void {
    $placeholders = static function (string $text): array {
        preg_match_all('/\{(\w+)\}/', $text, $matches);
        sort($matches[1]);

        return $matches[1];
    };

    foreach (AiOrchestratorUiFrontendTranslations::definitions() as $key => $tuple) {
        expect($tuple)->toHaveCount(4);

        foreach ($tuple as $text) {
            expect(trim($text))->not->toBe('');
        }

        foreach ([1, 2, 3] as $index) {
            expect($placeholders($tuple[$index]))->toBe($placeholders($tuple[0]));
        }
    }
});

test('the enumerations are fully labelled in the dictionary', function (): void {
    $dictionary = AiOrchestratorUiFrontendTranslations::all('en');

    foreach (TaskCapability::values() as $value) {
        expect($dictionary)->toHaveKey('AI_ORCH.V.capability.'.$value)->and($dictionary)->toHaveKey('AI_ORCH.UI.capability.help.'.$value);
    }

    foreach (AiProvider::values() as $value) {
        expect($dictionary)->toHaveKey('AI_ORCH.V.provider.'.$value);
    }

    foreach (DataResidencyMode::values() as $value) {
        expect($dictionary)->toHaveKey('AI_ORCH.V.mode.'.$value)
            ->and($dictionary)->toHaveKey('AI_ORCH.UI.sovereignty.help.'.$value)
            ->and($dictionary)->toHaveKey('AI_ORCH.UI.sovereignty.level.'.$value);
    }

    foreach (InvocationStatus::values() as $value) {
        expect($dictionary)->toHaveKey('AI_ORCH.V.status.'.$value);
    }
});

test('the console dictionary keeps its own namespace', function (): void {
    foreach (array_keys(AiOrchestratorUiFrontendTranslations::definitions()) as $key) {
        expect($key)->toStartWith('AI_ORCH.');
    }
});

test('an unsupported locale is refused', function (): void {
    expect(fn () => AiOrchestratorUiFrontendTranslations::all('es'))->toThrow(InvalidArgumentException::class);
});

test('the API texts exist in the four locales with the same keys', function (): void {
    $reference = Arr::dot(require lang_path('en/ai_orchestrator.php'));

    foreach (['it', 'de', 'fr'] as $locale) {
        $texts = Arr::dot(require lang_path($locale.'/ai_orchestrator.php'));

        expect(array_keys($texts))->toBe(array_keys($reference));

        foreach ($texts as $key => $text) {
            preg_match_all('/:(\w+)/', $text, $found);
            preg_match_all('/:(\w+)/', $reference[$key], $expected);
            sort($found[1]);
            sort($expected[1]);

            expect($found[1])->toBe($expected[1]);
        }
    }
});

test('every error code of the module has a message', function (): void {
    $errors = require lang_path('en/ai_orchestrator.php');

    foreach ([
        'tenant_not_found', 'routing_policy_missing', 'residency_blocked', 'residency_conflicts', 'budget_exceeded', 'budget_cap_invalid', 'provider_unavailable',
        'provider_auth_failed', 'model_not_found', 'provider_error', 'provider_bad_response', 'provider_not_supported', 'capability_not_supported', 'api_key_required',
        'endpoint_invalid', 'fallback_same_as_primary', 'prompt_required', 'vision_input_required', 'embedding_input_required', 'embedding_empty',
        'embedding_dimension_exceeded', 'rag_entity_invalid', 'rag_permission_invalid', 'rag_too_many_chunks',
    ] as $code) {
        expect($errors['errors'])->toHaveKey($code);
    }
});
