<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Carbon\CarbonImmutable;
use Illuminate\Http\JsonResponse;
use Modules\AttendanceTracking\Application\Handlers\GetAttendanceAnomaliesAndApprovalsHandler;
use Modules\AttendanceTracking\Application\Queries\GetAttendanceAnomaliesAndApprovalsQuery;
use Modules\AttendanceTracking\Http\Controllers\Concerns\InteractsWithAttendance;
use Modules\AttendanceTracking\Http\Requests\PeriodQueryRequest;
use Modules\AttendanceTracking\Http\Resources\ApprovalsResource;
use OpenApi\Attributes as OA;

/**
 * The work queue of the personnel office.
 */
final class ApprovalController extends Controller
{
    use ApiResponse;
    use InteractsWithAttendance;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/attendance/approvals', operationId: 'attendanceApprovals', summary: 'Pending corrections, days with anomalies and the overtime to approve, for a month', security: self::SECURITY, tags: ['Attendance'], responses: [new OA\Response(response: 200, description: 'Approvals queue')])]
    public function index(PeriodQueryRequest $request, GetAttendanceAnomaliesAndApprovalsHandler $handler): JsonResponse
    {
        $today = CarbonImmutable::now();
        $queue = $handler->handle(new GetAttendanceAnomaliesAndApprovalsQuery(
            (int) ($request->validated('year') ?? $today->year),
            (int) ($request->validated('month') ?? $today->month),
            $request->filled('jurisdiction') ? (string) $request->validated('jurisdiction') : null,
            $request->filled('employee_id') ? (string) $request->validated('employee_id') : null,
        ));

        return $this->successResponse(new ApprovalsResource($queue), $this->message('loaded'));
    }
}
