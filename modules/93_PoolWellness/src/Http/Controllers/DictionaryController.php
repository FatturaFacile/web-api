<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\PoolWellness\Application\Services\PoolCatalog;
use Modules\PoolWellness\Application\Services\PoolTexts;
use Modules\PoolWellness\Http\Controllers\Concerns\InteractsWithPool;
use Modules\PoolWellness\Models\Installation;
use OpenApi\Attributes as OA;

/**
 * The dictionary of the vertical: every text (labels, checklists, corrective actions, dosing instructions, enum labels, messages) of the POOL group of
 * the translation store in the language of the request, plus the catalogues with the codes the texts belong to. The frontend keeps no text of its own.
 */
final class DictionaryController extends Controller
{
    use ApiResponse;
    use InteractsWithPool;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/verticals/pool-wellness/dictionary', operationId: 'poolWellnessDictionary', summary: 'Texts (it, de, fr, en) and catalogues of the pool and wellness vertical', security: self::SECURITY, tags: ['Pool Wellness'], responses: [new OA\Response(response: 200, description: 'Dictionary')])]
    public function dictionary(PoolTexts $texts, PoolCatalog $catalog): JsonResponse
    {
        Gate::authorize('viewAny', Installation::class);

        return $this->successResponse(['locale' => $texts->locale(), 'texts' => $texts->all(), 'catalogs' => $catalog->catalogs()], $this->message('loaded'));
    }
}
