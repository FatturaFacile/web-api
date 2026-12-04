<?php

declare(strict_types=1);

use Modules\AiGovernance\Application\Services\RoutingPolicyService;
use Modules\AiGovernance\Application\Services\SovereignLlmRouter;
use Modules\AiGovernance\Domain\Enums\DataSensitivityClass;
use Modules\AiGovernance\Domain\Enums\FeatureCode;
use Modules\AiGovernance\Domain\Enums\LlmProvider;
use Modules\AiGovernance\Domain\Exceptions\AiGovernanceRuleException;
use Modules\AiGovernance\Domain\Exceptions\SovereigntyPolicyViolationException;
use Modules\AiGovernance\Models\TenantLlmRoutingPolicy;

require_once __DIR__.'/AiGovernanceSupport.php';

beforeEach(function (): void {
    aigSetUp($this);
    $this->policy = aigPolicy($this);
    $this->router = app(SovereignLlmRouter::class);
});

/**
 * @param  array<string, mixed>  $overrides
 */
function aigRule(object $test, array $overrides = []): TenantLlmRoutingPolicy
{
    return TenantLlmRoutingPolicy::query()->create(array_merge([
        'tenant_id' => $test->tenant->id, 'data_sensitivity_class' => 'internal', 'primary_provider' => 'azure_openai_ch_north', 'model_name' => 'gpt-4o-mini',
        'endpoint_url' => 'https://ch.example.com', 'region_code' => 'CH', 'is_sovereign_local' => false, 'zero_data_retention' => true, 'is_active' => true,
    ], $overrides));
}

test('a fresh company gets a local route for every class and an inactive Swiss cloud option', function (): void {
    $rules = TenantLlmRoutingPolicy::query()->get();

    expect($rules)->toHaveCount(6)
        ->and($rules->where('is_active', true)->every(fn ($r): bool => $r->primary_provider === LlmProvider::OLLAMA && $r->is_sovereign_local))->toBeTrue()
        ->and($rules->where('is_active', false)->pluck('primary_provider')->unique()->values()->all())->toBe([LlmProvider::AZURE_OPENAI_CH_NORTH]);

    foreach (DataSensitivityClass::cases() as $class) {
        expect($this->router->resolve($this->policy, $class, FeatureCode::COPILOT)->sovereignLocal)->toBeTrue();
    }
});

test('restricted and confidential data never reach a non sovereign cloud route', function (): void {
    foreach ([DataSensitivityClass::RESTRICTED_HR_HEALTH_LEGAL, DataSensitivityClass::CONFIDENTIAL] as $class) {
        TenantLlmRoutingPolicy::query()->where('data_sensitivity_class', $class->value)->delete();
        aigRule($this, ['data_sensitivity_class' => $class->value, 'primary_provider' => 'openai_zdr', 'region_code' => 'US', 'zero_data_retention' => true]);
        aigRule($this, ['data_sensitivity_class' => $class->value, 'region_code' => 'CH', 'zero_data_retention' => false]);

        expect(fn () => $this->router->resolve($this->policy, $class, FeatureCode::COPILOT))->toThrow(SovereigntyPolicyViolationException::class);
    }
});

test('a Swiss or EU deployment with zero data retention serves confidential data', function (): void {
    TenantLlmRoutingPolicy::query()->where('data_sensitivity_class', 'confidential')->delete();
    aigRule($this, ['data_sensitivity_class' => 'confidential', 'primary_provider' => 'vertex_ai_eu', 'region_code' => 'EU', 'zero_data_retention' => true]);

    expect($this->router->resolve($this->policy, DataSensitivityClass::CONFIDENTIAL, FeatureCode::RAG)->provider)->toBe(LlmProvider::VERTEX_AI_EU);
});

test('the tenant regions and the zero data retention switch narrow the cloud routes', function (): void {
    $rule = aigRule($this, ['data_sensitivity_class' => 'public', 'primary_provider' => 'openai_zdr', 'region_code' => 'US']);
    TenantLlmRoutingPolicy::query()->where('data_sensitivity_class', 'public')->where('id', '!=', $rule->id)->delete();

    expect(fn () => $this->router->resolve($this->policy, DataSensitivityClass::PUBLIC, FeatureCode::OCR))->toThrow(SovereigntyPolicyViolationException::class);

    $this->policy->forceFill(['allowed_regions' => ['CH', 'EU', 'GLOBAL']])->save();

    expect($this->router->resolve($this->policy->refresh(), DataSensitivityClass::PUBLIC, FeatureCode::OCR)->region->value)->toBe('US');

    $rule->forceFill(['zero_data_retention' => false])->save();
    $this->policy->forceFill(['zero_data_retention_enforced' => true])->save();

    expect(fn () => $this->router->resolve($this->policy->refresh(), DataSensitivityClass::PUBLIC, FeatureCode::OCR))->toThrow(SovereigntyPolicyViolationException::class);
});

test('a rule written for a feature wins over the rule of the class, and inactive rules are ignored', function (): void {
    aigRule($this, ['data_sensitivity_class' => 'internal', 'feature_module' => 'ocr', 'primary_provider' => 'anthropic_eu', 'region_code' => 'EU', 'model_name' => 'ocr-model']);
    aigRule($this, ['data_sensitivity_class' => 'internal', 'feature_module' => 'rag', 'model_name' => 'rag-model', 'is_active' => false]);

    expect($this->router->resolve($this->policy, DataSensitivityClass::INTERNAL, FeatureCode::OCR)->model)->toBe('ocr-model')
        ->and($this->router->resolve($this->policy, DataSensitivityClass::INTERNAL, FeatureCode::RAG)->sovereignLocal)->toBeTrue();
});

test('the fallback of a rule is used only when it obeys the same rules', function (): void {
    $rule = aigRule($this, ['data_sensitivity_class' => 'internal', 'fallback_provider' => 'openai_zdr', 'fallback_region_code' => 'US', 'fallback_zero_data_retention' => true]);
    $primary = $this->router->primaryRoute($rule);

    expect($this->router->fallbackOf($primary, $this->policy, DataSensitivityClass::INTERNAL))->toBeNull();

    $this->policy->forceFill(['allowed_regions' => ['CH', 'EU', 'GLOBAL']])->save();

    expect($this->router->fallbackOf($primary, $this->policy->refresh(), DataSensitivityClass::INTERNAL)?->provider)->toBe(LlmProvider::OPENAI_ZDR)
        ->and($this->router->fallbackOf($primary, $this->policy, DataSensitivityClass::CONFIDENTIAL))->toBeNull();
});

test('a rule that would send confidential data to a non sovereign model is refused when written', function (): void {
    $service = app(RoutingPolicyService::class);
    $payload = ['data_sensitivity_class' => 'confidential', 'primary_provider' => 'openai_zdr', 'model_name' => 'gpt-4o', 'region_code' => 'US', 'zero_data_retention' => true];

    expect(fn () => $service->create((string) $this->tenant->id, $payload, null))->toThrow(AiGovernanceRuleException::class)
        ->and(fn () => $service->create((string) $this->tenant->id, ['primary_provider' => 'azure_openai_ch_north', 'region_code' => 'CH', 'zero_data_retention' => true, 'fallback_provider' => 'openai_zdr', 'fallback_region_code' => 'US', 'fallback_zero_data_retention' => true] + $payload, null))->toThrow(AiGovernanceRuleException::class)
        ->and(fn () => $service->create((string) $this->tenant->id, ['primary_provider' => 'azure_openai_ch_north', 'is_sovereign_local' => true] + $payload, null))->toThrow(AiGovernanceRuleException::class);

    $created = $service->create((string) $this->tenant->id, ['primary_provider' => 'ollama', 'model_name' => 'llama', 'region_code' => 'CH'] + $payload, null);

    expect($created->is_sovereign_local)->toBeTrue();
});

test('the connection test probes the primary route and reports a failure without throwing', function (): void {
    $rule = aigRule($this);
    aigFakeLlm('pong');

    $ok = app(RoutingPolicyService::class)->test((string) $this->tenant->id, (string) $rule->id);

    expect($ok['ok'])->toBeTrue()->and($ok['results'][0]['which'])->toBe('primary');

    aigFakeLlm('x', 1, 1, true);
    $failed = app(RoutingPolicyService::class)->test((string) $this->tenant->id, (string) $rule->id);

    expect($failed['ok'])->toBeFalse()->and($failed['results'][0]['error'])->toBe('test');
});
