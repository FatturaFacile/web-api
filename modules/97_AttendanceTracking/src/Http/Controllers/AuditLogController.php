<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\AttendanceTracking\Application\Services\AttendanceDirectory;
use Modules\AttendanceTracking\Application\Services\TimeEntryAuditLogService;
use Modules\AttendanceTracking\Http\Controllers\Concerns\InteractsWithAttendance;
use Modules\AttendanceTracking\Http\Requests\AuditLogFilterRequest;
use Modules\AttendanceTracking\Http\Resources\TimeEntryAuditLogResource;
use Modules\AttendanceTracking\Models\EmployeeAttendanceProfile;
use OpenApi\Attributes as OA;

/**
 * Read-only access to the strictly immutable time entry audit log (punch creation, manual rectifications, approvals, rejections).
 */
final class AuditLogController extends Controller
{
    use ApiResponse;
    use InteractsWithAttendance;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/attendance/audit-logs', operationId: 'attendanceAuditLogsIndex', summary: 'Immutable time entry audit log (own entries for employees, all or filtered by employee_id for HR/managers)', security: self::SECURITY, tags: ['Attendance'], responses: [new OA\Response(response: 200, description: 'Audit logs')])]
    public function index(AuditLogFilterRequest $request, AttendanceDirectory $directory, TimeEntryAuditLogService $service): JsonResponse
    {
        $manager = Gate::allows('manage', EmployeeAttendanceProfile::class);
        $filters = $request->validated();

        if (! $manager) {
            $filters['employee_id'] = (string) $directory->employeeOfUser($request->user())->id;
        }

        $perPage = (int) ($filters['per_page'] ?? $this->perPage());

        return $this->paged($service->paginate($filters, $perPage), TimeEntryAuditLogResource::class);
    }
}
