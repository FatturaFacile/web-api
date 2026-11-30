<?php

declare(strict_types=1);

namespace App\Http\Controllers\Api\V1;

use App\Http\Controllers\Controller;
use App\Http\Requests\Auth\MfaComplianceReportRequest;
use App\Http\Resources\MfaComplianceRowResource;
use App\Http\Resources\SecurityPostureResource;
use App\Http\Responses\ApiResponse;
use App\Models\Tenant;
use App\Queries\Security\GetTenantSecurityPostureScoreHandler;
use App\Queries\Security\GetTenantSecurityPostureScoreQuery;
use App\Queries\Security\GetUsersWithoutMfaEnrolledReportHandler;
use App\Queries\Security\GetUsersWithoutMfaEnrolledReportQuery;
use App\Services\Tenancy\TenantContext;
use Illuminate\Http\JsonResponse;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\Response;

/**
 * The read side of the tenant security configurator (Mod 114): the posture score with its recommendations, and the
 * second factor compliance report of the members. Reserved to owners and administrators (module `system`).
 */
class SecurityPostureController extends Controller
{
    use ApiResponse;

    public function __construct(
        private readonly TenantContext $tenantContext,
        private readonly GetTenantSecurityPostureScoreHandler $scores,
        private readonly GetUsersWithoutMfaEnrolledReportHandler $report,
    ) {}

    #[OA\Get(
        path: '/api/v1/settings/security/posture',
        operationId: 'getSecurityPostureScore',
        description: 'The security posture score (0-100) of the active tenant, computed in real time from its policy and the second factor adoption of its members: the points of each category (password strength, breached password check, second factor enforcement, adoption, phishing-resistant passkeys, conditional access, session controls), the grade, and the recommendations ordered by the points they would add. Each recommendation names the policy setting that fixes it and a translation key of the API-served dictionary.',
        summary: 'Tenant security posture score',
        security: [['bearerAuth' => []]],
        tags: ['Settings'],
        responses: [
            new OA\Response(response: 200, description: 'The score', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
            new OA\Response(response: 401, description: 'Unauthenticated', content: new OA\JsonContent(ref: '#/components/schemas/ApiErrorResponse')),
            new OA\Response(response: 403, description: 'Only owners and administrators', content: new OA\JsonContent(ref: '#/components/schemas/ApiErrorResponse')),
        ]
    )]
    public function posture(): JsonResponse
    {
        $result = $this->scores->handle(new GetTenantSecurityPostureScoreQuery((string) $this->activeTenant()->id));

        return $this->successResponse(
            data: SecurityPostureResource::make($result),
            message: __('advanced_auth.messages.posture_retrieved'),
        );
    }

    #[OA\Get(
        path: '/api/v1/settings/security/mfa-report',
        operationId: 'getSecurityMfaComplianceReport',
        description: 'The members of the active tenant with their second factor compliance: role, whether the policy requires a factor of them, the enrolled methods, the status (compliant, grace, non_compliant, not_required), the end of the grace period and the last sign-in. Without a status filter only the members who have no factor are listed. Filters: status, role, search (name or email), page, per_page.',
        summary: 'Second factor compliance report',
        security: [['bearerAuth' => []]],
        tags: ['Settings'],
        parameters: [
            new OA\Parameter(name: 'status', in: 'query', required: false, schema: new OA\Schema(type: 'string', enum: ['compliant', 'grace', 'non_compliant', 'not_required'])),
            new OA\Parameter(name: 'role', in: 'query', required: false, schema: new OA\Schema(type: 'string')),
            new OA\Parameter(name: 'search', in: 'query', required: false, schema: new OA\Schema(type: 'string')),
            new OA\Parameter(name: 'per_page', in: 'query', required: false, schema: new OA\Schema(type: 'integer', minimum: 5, maximum: 100, default: 25)),
            new OA\Parameter(name: 'page', in: 'query', required: false, schema: new OA\Schema(type: 'integer', minimum: 1, default: 1)),
        ],
        responses: [
            new OA\Response(response: 200, description: 'A page of members', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'array', items: new OA\Items(type: 'object'))])),
            new OA\Response(response: 401, description: 'Unauthenticated', content: new OA\JsonContent(ref: '#/components/schemas/ApiErrorResponse')),
            new OA\Response(response: 403, description: 'Only owners and administrators', content: new OA\JsonContent(ref: '#/components/schemas/ApiErrorResponse')),
            new OA\Response(response: 422, description: 'Validation error', content: new OA\JsonContent(ref: '#/components/schemas/ApiValidationErrorResponse')),
        ]
    )]
    public function mfaReport(MfaComplianceReportRequest $request): JsonResponse
    {
        $result = $this->report->handle(new GetUsersWithoutMfaEnrolledReportQuery(
            tenantId: (string) $this->activeTenant()->id,
            status: $request->validated('status'),
            role: $request->validated('role'),
            search: $request->validated('search'),
            page: (int) $request->integer('page', 1),
            perPage: (int) $request->integer('per_page', 25),
        ));

        return $this->successResponse(
            data: array_map(fn (array $row): array => (new MfaComplianceRowResource($row))->resolve($request), $result['rows']),
            message: __('advanced_auth.messages.mfa_report_retrieved'),
            meta: [
                'current_page' => $result['page'],
                'per_page' => $result['per_page'],
                'total' => $result['total'],
                'last_page' => $result['last_page'],
            ],
        );
    }

    private function activeTenant(): Tenant
    {
        $tenant = $this->tenantContext->getTenant();
        abort_if($tenant === null, Response::HTTP_BAD_REQUEST, 'Missing tenant context.');

        return $tenant;
    }
}
