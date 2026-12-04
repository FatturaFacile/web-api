<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use App\Models\PosTerminal;
use Illuminate\Http\JsonResponse;
use Modules\PosTerminal\Application\Services\PosCustomerService;
use Modules\PosTerminal\Application\Services\PosTenderService;
use Modules\PosTerminal\Application\Services\TerminalSettings;
use Modules\PosTerminal\Http\Controllers\Concerns\InteractsWithPos;
use Modules\PosTerminal\Http\Requests\GiftCardLookupRequest;
use Modules\PosTerminal\Http\Requests\LoyaltyLookupRequest;
use Modules\PosTerminal\Http\Requests\QuickCustomerRequest;
use OpenApi\Attributes as OA;

/**
 * Counter lookups: quick customer creation, gift card balance and loyalty points.
 */
final class PosLookupController extends Controller
{
    use ApiResponse;
    use InteractsWithPos;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Post(path: '/api/v1/pos-terminal/customers/quick', operationId: 'posTerminalCustomersQuick', summary: 'Quick-create a walk-in B2B or B2C customer at the counter', security: self::SECURITY, tags: ['POS Terminal'], responses: [new OA\Response(response: 201, description: 'Customer')])]
    public function quickCustomer(QuickCustomerRequest $request, PosCustomerService $customers): JsonResponse
    {
        return $this->createdResponse($customers->row($customers->findOrCreate($request->validated())), $this->message('customer_saved'));
    }

    #[OA\Post(path: '/api/v1/pos-terminal/gift-cards/lookup', operationId: 'posTerminalGiftCardsLookup', summary: 'Balance and status of a gift card', security: self::SECURITY, tags: ['POS Terminal'], responses: [new OA\Response(response: 200, description: 'Gift card')])]
    public function giftCard(GiftCardLookupRequest $request, PosTenderService $tenders): JsonResponse
    {
        return $this->successResponse($tenders->lookupGiftCard((string) $request->validated('code')), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/pos-terminal/loyalty/lookup', operationId: 'posTerminalLoyaltyLookup', summary: 'Loyalty points of a customer and their value', security: self::SECURITY, tags: ['POS Terminal'], responses: [new OA\Response(response: 200, description: 'Loyalty')])]
    public function loyalty(LoyaltyLookupRequest $request, PosTenderService $tenders): JsonResponse
    {
        $terminal = $request->validated('pos_terminal_id') === null ? null : PosTerminal::query()->find((string) $request->validated('pos_terminal_id'));
        $pointValue = $terminal instanceof PosTerminal ? TerminalSettings::of($terminal)->loyaltyPointValue : '0.0100';

        return $this->successResponse($tenders->lookupLoyalty((string) $request->validated('customer_id'), $pointValue), $this->message('listed'));
    }
}
