<?php

declare(strict_types=1);

namespace Modules\ItalianVat\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Carbon\CarbonImmutable;
use Illuminate\Http\JsonResponse;
use Modules\ItalianVat\Http\Controllers\Concerns\ResolvesItalianVatContext;
use Modules\ItalianVat\Http\Requests\RegisterBridgeRequest;
use Modules\ItalianVat\Services\VatRegisterBridgeService;
use OpenApi\Attributes as OA;

/**
 * Brings the closed days of corrispettivi to the receipts register (sales and supplier invoices are recorded when they
 * are posted).
 */
final class VatRegisterBridgeController extends Controller
{
    use ApiResponse;
    use ResolvesItalianVatContext;

    public function __construct(private readonly VatRegisterBridgeService $bridge) {}

    #[OA\Post(path: '/api/v1/italian-vat/register-bridge/corrispettivi', operationId: 'bridgeItalianVatCorrispettivi', summary: 'Record the closed days of corrispettivi in the receipts register', description: 'One line per day, VAT rate and nature. Idempotent: a day already recorded adds nothing. A group that cannot be recorded (no nature on a zero-rate line, period closed by a definitive print) is returned in skipped.', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Italian VAT'], responses: [new OA\Response(response: 200, description: 'Lines recorded, already present and skipped')])]
    public function corrispettivi(RegisterBridgeRequest $request): JsonResponse
    {
        $data = $request->validated();

        return $this->successResponse($this->bridge->recordCorrispettivi($this->tenantId(), CarbonImmutable::parse((string) $data['from']), CarbonImmutable::parse((string) $data['to'])));
    }
}
