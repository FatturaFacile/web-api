<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Application\Services;

use Modules\AiGovernance\Domain\Enums\ActionCategory;
use Modules\AiGovernance\Domain\Enums\DataSensitivityClass;
use Modules\AiGovernance\Domain\Enums\FeatureCode;
use Modules\AiGovernance\Domain\Enums\RedactionMode;
use Modules\AiGovernance\Domain\Services\RedactionOptions;
use Modules\AiGovernance\Domain\Services\ReversiblePiiDetectorAndRedactor;

/**
 * Sandbox of the DPO: shows what the gateway would do with a text (the personal data it finds, the placeholders, the route it would take and whether a
 * human review would follow) without calling any model, storing a vault entry or writing to the register. The text is never persisted or logged.
 */
final class PlaygroundService
{
    public function __construct(
        private readonly AiPolicyService $policies,
        private readonly TenantNameDictionary $names,
        private readonly ReversiblePiiDetectorAndRedactor $redactor,
        private readonly SovereignLlmRouter $router,
    ) {}

    /**
     * @return array<string, mixed>
     */
    public function testRedaction(string $tenantId, string $text, DataSensitivityClass $class, FeatureCode $feature, ?RedactionMode $mode, ?ActionCategory $category): array
    {
        $policy = $this->policies->forTenant($tenantId);
        $names = $this->names->forTenant($tenantId);
        $requested = $mode ?? $policy->default_redaction_mode;
        // Audit only sends nothing redacted in the sandbox: the preview always shows the strict view.
        $effective = $requested === RedactionMode::AUDIT_ONLY ? RedactionMode::STRICT : $requested;
        $result = $this->redactor->redact($text, new RedactionOptions($effective, $policy->disabledPiiTypes(), $policy->customPatterns(), $names['persons'], $names['organizations']));
        $category ??= ActionCategory::tryFrom((string) config('ai_governance.feature_action_category.'.$feature->value)) ?? ActionCategory::NONE;

        $entities = [];

        foreach (array_keys($result->mapping) as $token) {
            $entities[] = [
                'token' => $token,
                'type' => substr($token, 1, (int) strrpos($token, '_') - 1),
                'occurrences' => substr_count($result->redactedText, $token),
            ];
        }

        return [
            'original' => $text,
            'redacted' => $result->redactedText,
            'redaction_mode' => $requested->value,
            'entities' => $entities,
            'counts' => $result->counts,
            'entity_count' => $result->entityCount(),
            'routing' => $this->router->preview($policy, $category === ActionCategory::HR ? DataSensitivityClass::highest($class, DataSensitivityClass::RESTRICTED_HR_HEALTH_LEGAL) : $class, $feature),
            'requires_hitl' => $policy->requiresHitlFor($category),
            'action_category' => $category->value,
        ];
    }
}
