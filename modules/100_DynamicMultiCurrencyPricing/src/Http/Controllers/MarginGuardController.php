<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use App\Models\Product;
use App\Models\User;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\DynamicMultiCurrencyPricing\Application\Services\MarginProtectionGuardService;
use Modules\DynamicMultiCurrencyPricing\Domain\Enums\MarginDocumentType;
use Modules\DynamicMultiCurrencyPricing\Http\Controllers\Concerns\InteractsWithFxPricing;
use Modules\DynamicMultiCurrencyPricing\Http\Requests\EvaluateMarginDocumentRequest;
use Modules\DynamicMultiCurrencyPricing\Http\Requests\MarginOverrideReasonRequest;
use Modules\DynamicMultiCurrencyPricing\Http\Requests\PreviewMarginLineRequest;
use Modules\DynamicMultiCurrencyPricing\Http\Resources\MarginGuardAlertResource;
use Modules\DynamicMultiCurrencyPricing\Models\MarginGuardAlert;
use OpenApi\Attributes as OA;

/**
 * Real-time margin protection of quotes and sales orders: the margin of every line at today's spot rate, the alerts it opens and the manager unlock.
 */
final class MarginGuardController extends Controller
{
    use ApiResponse;
    use InteractsWithFxPricing;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Post(path: '/api/v1/fx-pricing/margin-guard/evaluate', operationId: 'fxPricingMarginEvaluate', summary: 'Margin of every line of a quote or sales order at today\'s spot rate; breached lines open BLOCKED alerts', security: self::SECURITY, tags: ['FX Pricing'], responses: [new OA\Response(response: 200, description: 'Lines with margin status')])]
    public function evaluate(EvaluateMarginDocumentRequest $request, MarginProtectionGuardService $guard): JsonResponse
    {
        Gate::authorize('viewAny', MarginGuardAlert::class);
        $type = MarginDocumentType::from((string) $request->validated('document_type'));

        return $this->successResponse($guard->evaluateDocument($type, $guard->documentFor($type, (string) $request->validated('document_id'))), $this->message('margin_evaluated'));
    }

    #[OA\Post(path: '/api/v1/fx-pricing/margin-guard/preview-line', operationId: 'fxPricingMarginPreviewLine', summary: 'Margin of a line being typed (nothing is stored)', security: self::SECURITY, tags: ['FX Pricing'], responses: [new OA\Response(response: 200, description: 'Margin of the line')])]
    public function previewLine(PreviewMarginLineRequest $request, MarginProtectionGuardService $guard): JsonResponse
    {
        Gate::authorize('viewAny', MarginGuardAlert::class);
        $data = $request->validated();

        $evaluation = $guard->evaluateLine(
            Product::query()->find($data['product_id']),
            (string) $data['currency'],
            (string) $data['unit_price'],
            (string) ($data['discount_percentage'] ?? '0'),
            $data['price_list_id'] ?? null,
        );

        return $this->successResponse($evaluation->toArray(), $this->message('margin_evaluated'));
    }

    #[OA\Get(path: '/api/v1/fx-pricing/margin-guard/alerts', operationId: 'fxPricingMarginAlertsIndex', summary: 'Margin alerts, optionally of one document or status', security: self::SECURITY, tags: ['FX Pricing'], responses: [new OA\Response(response: 200, description: 'Alerts')])]
    public function alerts(): JsonResponse
    {
        Gate::authorize('viewAny', MarginGuardAlert::class);

        $query = MarginGuardAlert::query()->latest();

        foreach (['document_type', 'document_id', 'status'] as $filter) {
            if (request()->filled($filter)) {
                $query->where($filter, (string) request()->query($filter));
            }
        }

        return $this->paged($query->paginate($this->perPage()), MarginGuardAlertResource::class);
    }

    #[OA\Post(path: '/api/v1/fx-pricing/margin-guard/documents/{documentType}/{documentId}/unlock', operationId: 'fxPricingMarginUnlockDocument', summary: 'A manager unlocks every blocked alert of a document with a mandatory reason', security: self::SECURITY, tags: ['FX Pricing'], responses: [new OA\Response(response: 200, description: 'Unlocked alerts'), new OA\Response(response: 403, description: 'Missing approve-margin-override permission')])]
    public function unlockDocument(MarginOverrideReasonRequest $request, string $documentType, string $documentId, MarginProtectionGuardService $guard): JsonResponse
    {
        Gate::authorize('approveMarginOverride', MarginGuardAlert::class);
        $type = MarginDocumentType::from($documentType);

        /** @var User $manager */
        $manager = $request->user();
        $result = $guard->unlockDocument($type, $guard->documentFor($type, $documentId), $manager, (string) $request->validated('override_reason'));

        return $this->successResponse(['unlocked' => $result['unlocked'], 'alerts' => MarginGuardAlertResource::collection($result['alerts'])], $this->message('margin_unlocked'));
    }

    #[OA\Post(path: '/api/v1/fx-pricing/margin-guard/alerts/{id}/unlock', operationId: 'fxPricingMarginUnlockAlert', summary: 'A manager approves one blocked alert with a mandatory reason', security: self::SECURITY, tags: ['FX Pricing'], responses: [new OA\Response(response: 200, description: 'Alert'), new OA\Response(response: 403, description: 'Missing approve-margin-override permission')])]
    public function unlock(MarginOverrideReasonRequest $request, string $id, MarginProtectionGuardService $guard): JsonResponse
    {
        Gate::authorize('approveMarginOverride', MarginGuardAlert::class);

        /** @var User $manager */
        $manager = $request->user();
        $alert = $guard->unlock(MarginGuardAlert::query()->findOrFail($id), $manager, (string) $request->validated('override_reason'));

        return $this->successResponse(new MarginGuardAlertResource($alert), $this->message('margin_unlocked'));
    }

    #[OA\Post(path: '/api/v1/fx-pricing/margin-guard/alerts/{id}/reject', operationId: 'fxPricingMarginRejectAlert', summary: 'A manager rejects a blocked alert: the document stays blocked', security: self::SECURITY, tags: ['FX Pricing'], responses: [new OA\Response(response: 200, description: 'Alert'), new OA\Response(response: 403, description: 'Missing approve-margin-override permission')])]
    public function reject(MarginOverrideReasonRequest $request, string $id, MarginProtectionGuardService $guard): JsonResponse
    {
        Gate::authorize('approveMarginOverride', MarginGuardAlert::class);

        /** @var User $manager */
        $manager = $request->user();
        $alert = $guard->reject(MarginGuardAlert::query()->findOrFail($id), $manager, (string) $request->validated('override_reason'));

        return $this->successResponse(new MarginGuardAlertResource($alert), $this->message('margin_rejected'));
    }
}
