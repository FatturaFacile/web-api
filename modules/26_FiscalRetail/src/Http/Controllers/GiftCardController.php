<?php

declare(strict_types=1);

namespace Modules\FiscalRetail\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Carbon;
use Modules\FiscalRetail\Http\Requests\GiftCardRequest;
use Modules\FiscalRetail\Http\Resources\RetailGiftCardResource;
use Modules\FiscalRetail\Models\RetailGiftCard;
use Modules\FiscalRetail\Services\GiftCardService;
use OpenApi\Attributes as OA;

/**
 * Gift cards, vouchers and store credit spent as a payment method at the till.
 */
final class GiftCardController extends Controller
{
    #[OA\Get(path: '/api/v1/fiscal-retail/pos/gift-cards', operationId: 'listRetailGiftCards', description: 'Gift cards, vouchers and store credit of the company, newest first; filter by status or type.', summary: 'List gift cards', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Fiscal Retail'], responses: [
        new OA\Response(response: 200, description: 'Gift cards'),
    ])]
    public function index(Request $request): JsonResponse
    {
        $this->authorize('viewAny', RetailGiftCard::class);

        $rows = RetailGiftCard::query()
            ->when($request->query('status') !== null, fn ($query) => $query->where('status', (string) $request->query('status')))
            ->when($request->query('type') !== null, fn ($query) => $query->where('type', (string) $request->query('type')))
            ->orderByDesc('created_at')
            ->limit(200)
            ->get();

        return response()->json(['data' => RetailGiftCardResource::collection($rows)->resolve()]);
    }

    #[OA\Post(path: '/api/v1/fiscal-retail/pos/gift-cards', operationId: 'storeRetailGiftCard', description: 'Issues a gift card, voucher or store credit for an amount; the code is generated when not given.', summary: 'Issue a gift card', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Fiscal Retail'], responses: [
        new OA\Response(response: 201, description: 'Gift card issued'),
        new OA\Response(response: 422, description: 'Validation error', content: new OA\JsonContent(ref: '#/components/schemas/ApiErrorResponse')),
    ])]
    public function store(GiftCardRequest $request, GiftCardService $cards): JsonResponse
    {
        $this->authorize('create', RetailGiftCard::class);
        $data = $request->validated();

        $card = $cards->issue(
            $data['type'],
            (string) $data['amount'],
            $data['contact_id'] ?? null,
            isset($data['expires_at']) ? Carbon::parse((string) $data['expires_at']) : null,
            $data['code'] ?? null,
            $request->user() !== null ? (string) $request->user()->getKey() : null,
        );

        return (new RetailGiftCardResource($card))->response()->setStatusCode(201);
    }

    #[OA\Get(path: '/api/v1/fiscal-retail/pos/gift-cards/lookup/{code}', operationId: 'lookupRetailGiftCard', description: 'Balance and status of a card, read at the till before the customer pays with it.', summary: 'Look up a gift card by code', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Fiscal Retail'], parameters: [new OA\Parameter(name: 'code', in: 'path', required: true, schema: new OA\Schema(type: 'string'))], responses: [
        new OA\Response(response: 200, description: 'Gift card'),
        new OA\Response(response: 422, description: 'Unknown code', content: new OA\JsonContent(ref: '#/components/schemas/ApiErrorResponse')),
    ])]
    public function lookup(string $code, GiftCardService $cards): JsonResponse
    {
        $this->authorize('viewAny', RetailGiftCard::class);

        return response()->json(['data' => (new RetailGiftCardResource($cards->find($code)))->resolve()]);
    }

    #[OA\Post(path: '/api/v1/fiscal-retail/pos/gift-cards/{id}/cancel', operationId: 'cancelRetailGiftCard', description: 'Cancels a card: its balance can no longer be spent.', summary: 'Cancel a gift card', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Fiscal Retail'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [
        new OA\Response(response: 200, description: 'Gift card cancelled'),
        new OA\Response(response: 404, description: 'Not found', content: new OA\JsonContent(ref: '#/components/schemas/ApiErrorResponse')),
    ])]
    public function cancel(Request $request, string $id, GiftCardService $cards): JsonResponse
    {
        $card = RetailGiftCard::query()->findOrFail($id);
        $this->authorize('update', $card);

        $card = $cards->cancel($card, $request->user() !== null ? (string) $request->user()->getKey() : null);

        return response()->json(['data' => (new RetailGiftCardResource($card))->resolve()]);
    }
}
