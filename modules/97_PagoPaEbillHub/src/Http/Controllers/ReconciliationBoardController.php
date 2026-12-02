<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\PagoPaEbillHub\Application\Queries\ReconciliationBoardQuery;
use Modules\PagoPaEbillHub\Http\Controllers\Concerns\InteractsWithHub;
use Modules\PagoPaEbillHub\Http\Resources\BankCreditResource;
use Modules\PagoPaEbillHub\Http\Resources\DebtPositionResource;
use Modules\PagoPaEbillHub\Http\Resources\FdrFlowResource;
use Modules\PagoPaEbillHub\Http\Resources\RtReceiptResource;
use Modules\PagoPaEbillHub\Models\PagoPaDebtPosition;
use OpenApi\Attributes as OA;

/**
 * Data of the three-column reconciliation cockpit.
 */
final class ReconciliationBoardController extends Controller
{
    use ApiResponse;
    use InteractsWithHub;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/fiscal/pagopa/reconciliation/board', operationId: 'pagopaReconciliationBoard', summary: 'Issued notices, receipts and flows, bank credits and the chain that links them (filter by config_id, from, to)', security: self::SECURITY, tags: ['PagoPA'], responses: [new OA\Response(response: 200, description: 'Board')])]
    public function __invoke(ReconciliationBoardQuery $query): JsonResponse
    {
        Gate::authorize('viewAny', PagoPaDebtPosition::class);
        $board = $query->handle($this->filters());

        return $this->successResponse([
            'notices' => DebtPositionResource::collection($board['notices']),
            'receipts' => RtReceiptResource::collection($board['receipts']),
            'flows' => FdrFlowResource::collection($board['flows']),
            'credits' => BankCreditResource::collection($board['credits']),
            'links' => $board['links'],
            'summary' => $board['summary'],
        ], $this->message('loaded'));
    }
}
