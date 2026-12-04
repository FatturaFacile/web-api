<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Modules\AiGovernance\Application\Services\PlaygroundService;
use Modules\AiGovernance\Domain\Enums\ActionCategory;
use Modules\AiGovernance\Domain\Enums\DataSensitivityClass;
use Modules\AiGovernance\Domain\Enums\FeatureCode;
use Modules\AiGovernance\Domain\Enums\LlmProvider;
use Modules\AiGovernance\Domain\Enums\PiiEntityType;
use Modules\AiGovernance\Domain\Enums\RedactionMode;
use Modules\AiGovernance\Domain\Enums\RegionCode;
use Modules\AiGovernance\Http\Controllers\Concerns\InteractsWithAiGovernance;
use Modules\AiGovernance\Http\Requests\TestRedactionRequest;
use OpenApi\Attributes as OA;

/**
 * DPO sandbox (no model is called) and the option lists of the screens.
 */
final class PlaygroundController extends Controller
{
    use ApiResponse;
    use InteractsWithAiGovernance;

    #[OA\Post(path: '/api/v1/ai-governance/playground/test-redaction', operationId: 'aiGovernancePlaygroundTestRedaction', summary: 'Preview the personal data found, the placeholders and the route a text would take, without calling a model', security: self::SECURITY, tags: ['AI Governance'], responses: [new OA\Response(response: 200, description: 'Preview')])]
    public function testRedaction(TestRedactionRequest $request, PlaygroundService $service): JsonResponse
    {
        $this->can('view');
        $data = $request->validated();

        return $this->successResponse($service->testRedaction(
            $this->tenantId(),
            $data['text'],
            DataSensitivityClass::from($data['data_sensitivity_class'] ?? DataSensitivityClass::INTERNAL->value),
            FeatureCode::from($data['feature_code'] ?? FeatureCode::COPILOT->value),
            isset($data['redaction_mode']) ? RedactionMode::from($data['redaction_mode']) : null,
            isset($data['action_category']) ? ActionCategory::from($data['action_category']) : null,
        ), $this->message('redaction_tested'));
    }

    #[OA\Get(path: '/api/v1/ai-governance/options', operationId: 'aiGovernanceOptions', summary: 'Values of the enumerations used by the AI governance screens (labels come from the dictionary)', security: self::SECURITY, tags: ['AI Governance'], responses: [new OA\Response(response: 200, description: 'Options')])]
    public function options(): JsonResponse
    {
        $this->can('selfService');

        return $this->successResponse([
            'sensitivity_classes' => DataSensitivityClass::values(),
            'features' => FeatureCode::values(),
            'budget_features' => FeatureCode::budgetValues(),
            'action_categories' => ActionCategory::values(),
            'redaction_modes' => RedactionMode::values(),
            'regions' => RegionCode::values(),
            'pii_entity_types' => PiiEntityType::values(),
            'providers' => array_map(static fn (LlmProvider $p): array => ['value' => $p->value, 'is_local' => $p->isLocal(), 'default_region' => $p->defaultRegion()->value], LlmProvider::cases()),
        ], $this->message('loaded'));
    }
}
