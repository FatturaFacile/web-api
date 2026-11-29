<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\StatisticalSurveys\Application\Queries\CatalogQueries;
use Modules\StatisticalSurveys\Application\Queries\ObligationQueries;
use Modules\StatisticalSurveys\Http\Controllers\Concerns\InteractsWithSurveys;
use Modules\StatisticalSurveys\Models\Obligation;
use OpenApi\Attributes as OA;

/**
 * The survey catalog (surveys, authorities, periodicities, export formats, mappable fields) and the dashboard counters of the obligations.
 */
final class CatalogController extends Controller
{
    use ApiResponse;
    use InteractsWithSurveys;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/statistical-surveys/catalog', operationId: 'statSurveyCatalog', summary: 'Supported surveys with authority, periodicity, export formats and sections', security: self::SECURITY, tags: ['Statistical surveys'], responses: [new OA\Response(response: 200, description: 'Catalog')])]
    public function catalog(CatalogQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', Obligation::class);

        return $this->successResponse($queries->catalog(), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/statistical-surveys/dashboard', operationId: 'statSurveyDashboard', summary: 'Active, upcoming, sanctionable, submitted and overdue obligations', security: self::SECURITY, tags: ['Statistical surveys'], responses: [new OA\Response(response: 200, description: 'Counters')])]
    public function dashboard(ObligationQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', Obligation::class);
        $year = request()->query('year');

        return $this->successResponse($queries->dashboard($year === null || $year === '' ? null : (int) $year), $this->message('loaded'));
    }
}
