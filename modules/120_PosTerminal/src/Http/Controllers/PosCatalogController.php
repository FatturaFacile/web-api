<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Modules\PosTerminal\Application\Handlers\GetPosProductCatalogSnapshotHandler;
use Modules\PosTerminal\Application\Queries\GetPosProductCatalogSnapshotQuery;
use Modules\PosTerminal\Http\Controllers\Concerns\InteractsWithPos;
use Modules\PosTerminal\Http\Requests\CatalogSnapshotRequest;
use OpenApi\Attributes as OA;

/**
 * Catalog snapshot cached by the clients for offline selling.
 */
final class PosCatalogController extends Controller
{
    use ApiResponse;
    use InteractsWithPos;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/pos-terminal/catalog-snapshot', operationId: 'posTerminalCatalogSnapshot', summary: 'Lightweight catalog snapshot of a terminal (products, barcodes, prices, VAT, customers, stock)', security: self::SECURITY, tags: ['POS Terminal'], responses: [new OA\Response(response: 200, description: 'Snapshot')])]
    public function snapshot(CatalogSnapshotRequest $request, GetPosProductCatalogSnapshotHandler $handler): JsonResponse
    {
        return $this->successResponse($handler->handle(new GetPosProductCatalogSnapshotQuery((string) $request->validated('pos_terminal_id'))), $this->message('listed'));
    }
}
