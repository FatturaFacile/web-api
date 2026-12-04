<?php

declare(strict_types=1);

namespace Modules\GoodsReceiving\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\GoodsReceiving\Http\Controllers\Concerns\InteractsWithGoodsReceiving;
use Modules\GoodsReceiving\Http\Requests\SaveQcRuleRequest;
use Modules\GoodsReceiving\Http\Requests\SaveToleranceSettingRequest;
use Modules\GoodsReceiving\Models\GoodsReceipt;
use Modules\GoodsReceiving\Services\GoodsReceivingSettingsService;
use OpenApi\Attributes as OA;

/**
 * Delivery tolerance settings and incoming quality-control protocols (reading: every member; writing: buyers).
 */
final class GoodsReceivingSettingsController extends Controller
{
    use ApiResponse;
    use InteractsWithGoodsReceiving;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/goods-receipts/tolerance-settings', operationId: 'goodsReceivingToleranceIndex', summary: 'Delivery tolerance settings and the effective tenant default', security: self::SECURITY, tags: ['Goods Receiving'], responses: [new OA\Response(response: 200, description: 'Settings')])]
    public function tolerances(GoodsReceivingSettingsService $service): JsonResponse
    {
        Gate::authorize('viewAny', GoodsReceipt::class);
        $result = $service->tolerances();

        return $this->successResponse($result['items'], $this->message('listed'), 200, ['effective_tenant_default' => $result['effective_tenant_default']]);
    }

    #[OA\Put(path: '/api/v1/goods-receipts/tolerance-settings', operationId: 'goodsReceivingToleranceSave', summary: 'Create or change the delivery tolerance of a scope', security: self::SECURITY, tags: ['Goods Receiving'], responses: [new OA\Response(response: 200, description: 'Saved'), new OA\Response(response: 403, description: 'Not allowed')])]
    public function saveTolerance(SaveToleranceSettingRequest $request, GoodsReceivingSettingsService $service): JsonResponse
    {
        Gate::authorize('manageSettings', GoodsReceipt::class);
        $setting = $service->saveTolerance($request->validated());

        return $this->successResponse([
            'id' => (string) $setting->id,
            'scope_type' => $setting->scope_type->value,
            'scope_id' => $setting->scope_id !== null ? (string) $setting->scope_id : null,
            'over_delivery_tolerance_pct' => (string) $setting->over_delivery_tolerance_pct,
            'under_delivery_tolerance_pct' => (string) $setting->under_delivery_tolerance_pct,
            'enforcement_mode' => $setting->enforcement_mode->value,
        ], $this->message('settings_saved'));
    }

    #[OA\Delete(path: '/api/v1/goods-receipts/tolerance-settings/{id}', operationId: 'goodsReceivingToleranceDelete', summary: 'Remove a tolerance override', security: self::SECURITY, tags: ['Goods Receiving'], responses: [new OA\Response(response: 200, description: 'Removed'), new OA\Response(response: 422, description: 'The tenant default cannot be removed')])]
    public function deleteTolerance(string $id, GoodsReceivingSettingsService $service): JsonResponse
    {
        Gate::authorize('manageSettings', GoodsReceipt::class);
        $service->deleteTolerance($id);

        return $this->successResponse(null, $this->message('settings_deleted'));
    }

    #[OA\Get(path: '/api/v1/goods-receipts/qc-rules', operationId: 'goodsReceivingQcRulesIndex', summary: 'Incoming quality-control protocols', security: self::SECURITY, tags: ['Goods Receiving'], responses: [new OA\Response(response: 200, description: 'Rules')])]
    public function qcRules(GoodsReceivingSettingsService $service): JsonResponse
    {
        Gate::authorize('viewAny', GoodsReceipt::class);

        return $this->successResponse($service->qcRules(), $this->message('listed'));
    }

    #[OA\Put(path: '/api/v1/goods-receipts/qc-rules', operationId: 'goodsReceivingQcRuleSave', summary: 'Create or change an incoming quality-control protocol', security: self::SECURITY, tags: ['Goods Receiving'], responses: [new OA\Response(response: 200, description: 'Saved'), new OA\Response(response: 403, description: 'Not allowed')])]
    public function saveQcRule(SaveQcRuleRequest $request, GoodsReceivingSettingsService $service): JsonResponse
    {
        Gate::authorize('manageSettings', GoodsReceipt::class);
        $rule = $service->saveQcRule($request->validated());

        return $this->successResponse([
            'id' => (string) $rule->id,
            'scope_type' => $rule->scope_type->value,
            'scope_id' => (string) $rule->scope_id,
            'is_required' => $rule->is_required,
            'notes' => $rule->notes,
        ], $this->message('settings_saved'));
    }

    #[OA\Delete(path: '/api/v1/goods-receipts/qc-rules/{id}', operationId: 'goodsReceivingQcRuleDelete', summary: 'Remove an incoming quality-control protocol', security: self::SECURITY, tags: ['Goods Receiving'], responses: [new OA\Response(response: 200, description: 'Removed')])]
    public function deleteQcRule(string $id, GoodsReceivingSettingsService $service): JsonResponse
    {
        Gate::authorize('manageSettings', GoodsReceipt::class);
        $service->deleteQcRule($id);

        return $this->successResponse(null, $this->message('settings_deleted'));
    }
}
