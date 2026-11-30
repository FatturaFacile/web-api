<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\PrivateSecurityVigilance\Application\Queries\DashboardQueries;
use Modules\PrivateSecurityVigilance\Application\Services\ComplianceService;
use Modules\PrivateSecurityVigilance\Http\Controllers\Concerns\InteractsWithPrivateSecurity;
use Modules\PrivateSecurityVigilance\Models\OperationalAlert;
use Modules\PrivateSecurityVigilance\Models\SecurityGuard;
use OpenApi\Attributes as OA;

/**
 * Console of the central operations room: KPIs and the compliance matrix of the roster.
 */
final class DashboardController extends Controller
{
    use ApiResponse;
    use InteractsWithPrivateSecurity;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/private-security/dashboard', operationId: 'privateSecurityDashboard', summary: 'KPIs, active shifts and open alerts of the central operations room', security: self::SECURITY, tags: ['Private Security'], responses: [new OA\Response(response: 200, description: 'Dashboard')])]
    public function dashboard(DashboardQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', OperationalAlert::class);

        return $this->successResponse($queries->dashboard(), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/private-security/compliance-matrix', operationId: 'privateSecurityComplianceMatrix', summary: 'Expiry matrix of the mandatory documents of every active guard', security: self::SECURITY, tags: ['Private Security'], responses: [new OA\Response(response: 200, description: 'Matrix')])]
    public function matrix(ComplianceService $compliance): JsonResponse
    {
        Gate::authorize('viewAny', SecurityGuard::class);

        return $this->successResponse($compliance->matrix(), $this->message('loaded'));
    }
}
