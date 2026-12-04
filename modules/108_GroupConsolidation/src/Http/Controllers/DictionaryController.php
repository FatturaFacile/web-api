<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Modules\GroupConsolidation\Application\Queries\ConsolidationQueries;
use Modules\GroupConsolidation\Http\Controllers\Concerns\InteractsWithGroupConsolidation;
use OpenApi\Attributes as OA;

/**
 * Option lists of the screens and the group chart of accounts presets.
 */
final class DictionaryController extends Controller
{
    use ApiResponse;
    use InteractsWithGroupConsolidation;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/group-consolidation/dictionary', operationId: 'groupConsolidationDictionary', summary: 'Option lists of the group consolidation screens (standards, methods, phases, tags, companies)', security: self::SECURITY, tags: ['Group consolidation'], responses: [new OA\Response(response: 200, description: 'Dictionary')])]
    public function dictionary(ConsolidationQueries $queries): JsonResponse
    {
        return $this->successResponse($queries->dictionary(), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/group-consolidation/coa-presets', operationId: 'groupConsolidationChartPresets', summary: 'Group chart of accounts presets by accounting standard', security: self::SECURITY, tags: ['Group consolidation'], responses: [new OA\Response(response: 200, description: 'Presets')])]
    public function chartPresets(Request $request, ConsolidationQueries $queries): JsonResponse
    {
        return $this->successResponse($queries->chartPresets($request->query('standard') !== null ? (string) $request->query('standard') : null), $this->message('loaded'));
    }
}
