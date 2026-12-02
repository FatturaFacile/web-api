<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Modules\TransferPricing\Application\Services\TransferPricingDictionary;
use Modules\TransferPricing\Http\Controllers\Concerns\InteractsWithTransferPricing;
use OpenApi\Attributes as OA;

/**
 * Lookups of the responsibility center and transfer pricing screens.
 */
final class LookupController extends Controller
{
    use ApiResponse;
    use InteractsWithTransferPricing;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/responsibility-centers/dictionary', operationId: 'responsibilityCentersDictionary', summary: 'Enumerations, cost centers and companies for the responsibility center screens', security: self::SECURITY, tags: ['Responsibility centers'], responses: [new OA\Response(response: 200, description: 'Lookups')])]
    public function responsibilityCenters(TransferPricingDictionary $dictionary): JsonResponse
    {
        return $this->successResponse($dictionary->responsibilityCenters(), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/transfer-pricing/dictionary', operationId: 'transferPricingDictionary', summary: 'Enumerations, group entities, cost centers and contacts for the transfer pricing screens', security: self::SECURITY, tags: ['Transfer pricing'], responses: [new OA\Response(response: 200, description: 'Lookups')])]
    public function transferPricing(TransferPricingDictionary $dictionary): JsonResponse
    {
        return $this->successResponse($dictionary->transferPricing(), $this->message('loaded'));
    }
}
