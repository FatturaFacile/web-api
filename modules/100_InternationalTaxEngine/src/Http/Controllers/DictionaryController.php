<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\InternationalTaxEngine\Application\Queries\GetTaxEngineDictionaryHandler;
use Modules\InternationalTaxEngine\Application\Queries\GetTaxEngineDictionaryQuery;
use Modules\InternationalTaxEngine\Http\Controllers\Concerns\InteractsWithTaxEngine;
use Modules\InternationalTaxEngine\Models\VatCode;
use OpenApi\Attributes as OA;

/**
 * The dictionary of the module: every text of the TAXENG group of the translation store in the language of the request plus the catalogues of codes.
 * The frontend keeps no text of its own.
 */
final class DictionaryController extends Controller
{
    use ApiResponse;
    use InteractsWithTaxEngine;

    #[OA\Get(path: '/api/v1/tax-engine/dictionary', operationId: 'taxEngineDictionary', summary: 'Texts (it, de, fr, en) and catalogues of the international tax engine', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Tax engine'], responses: [new OA\Response(response: 200, description: 'Dictionary')])]
    public function dictionary(GetTaxEngineDictionaryHandler $handler): JsonResponse
    {
        Gate::authorize('viewAny', VatCode::class);

        return $this->successResponse($handler->handle(new GetTaxEngineDictionaryQuery($this->locale())), $this->message('loaded'));
    }
}
