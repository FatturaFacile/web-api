<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Modules\PosTerminal\Http\Controllers\Concerns\InteractsWithPos;
use Modules\PosTerminal\Http\Resources\PosZReportResource;
use Modules\PosTerminal\Models\PosZReport;
use OpenApi\Attributes as OA;

/**
 * Historical Z reports of the terminals.
 */
final class PosReportController extends Controller
{
    use ApiResponse;
    use InteractsWithPos;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/pos-terminal/z-reports', operationId: 'posTerminalZReportsIndex', summary: 'Z report history (filter by terminal)', security: self::SECURITY, tags: ['POS Terminal'], responses: [new OA\Response(response: 200, description: 'Z reports')])]
    public function index(): JsonResponse
    {
        $query = PosZReport::query()->orderByDesc('generated_at');

        if (request()->filled('pos_terminal_id')) {
            $query->where('pos_terminal_id', (string) request()->query('pos_terminal_id'));
        }

        return $this->paged($query->paginate($this->perPage()), PosZReportResource::class);
    }

    #[OA\Get(path: '/api/v1/pos-terminal/z-reports/{id}', operationId: 'posTerminalZReportsShow', summary: 'Show a Z report', security: self::SECURITY, tags: ['POS Terminal'], responses: [new OA\Response(response: 200, description: 'Z report')])]
    public function show(string $id): JsonResponse
    {
        return $this->successResponse(new PosZReportResource(PosZReport::query()->findOrFail($id)), $this->message('listed'));
    }
}
