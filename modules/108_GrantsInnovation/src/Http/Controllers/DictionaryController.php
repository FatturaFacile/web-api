<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\GrantsInnovation\Application\Queries\GrantsDashboardQuery;
use Modules\GrantsInnovation\Application\Services\GrantsDictionary;
use Modules\GrantsInnovation\Application\Services\ReferenceData;
use Modules\GrantsInnovation\Http\Controllers\Concerns\InteractsWithGrants;
use Modules\GrantsInnovation\Models\InnovationProject;
use OpenApi\Attributes as OA;

/**
 * The dictionary of the module (every text of the GRANTS group of the translation store in the language of the request, plus the catalogues: Innosuisse
 * caps, F24 tax codes, partners, statutory clauses, enumerations) and the dashboard (cruscotto finanza agevolata). The frontend keeps no text of its own.
 */
final class DictionaryController extends Controller
{
    use ApiResponse;
    use InteractsWithGrants;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/grants/dictionary', operationId: 'grantsDictionary', summary: 'Texts (it, de, fr, en) and catalogues of the grants and innovation module', security: self::SECURITY, tags: ['Grants'], responses: [new OA\Response(response: 200, description: 'Dictionary')])]
    public function dictionary(GrantsDictionary $dictionary, ReferenceData $reference): JsonResponse
    {
        Gate::authorize('viewAny', InnovationProject::class);

        return $this->successResponse(['locale' => $dictionary->language(), 'texts' => $dictionary->texts(), 'catalogs' => $reference->catalogs()], $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/grants/dashboard', operationId: 'grantsDashboard', summary: 'Cruscotto finanza agevolata: KPI cards, five pillar traffic light per asset, Swiss cash and in-kind balance', security: self::SECURITY, tags: ['Grants'], responses: [new OA\Response(response: 200, description: 'Dashboard')])]
    public function dashboard(GrantsDashboardQuery $query): JsonResponse
    {
        Gate::authorize('viewAny', InnovationProject::class);

        return $this->successResponse($query->run(), $this->message('loaded'));
    }
}
