<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Carbon\CarbonImmutable;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\AttendanceTracking\Application\Commands\RequestAttendanceCorrectionAnomalyCommand;
use Modules\AttendanceTracking\Application\Commands\ReviewAttendanceCorrectionCommand;
use Modules\AttendanceTracking\Application\Handlers\RequestAttendanceCorrectionAnomalyHandler;
use Modules\AttendanceTracking\Application\Handlers\ReviewAttendanceCorrectionHandler;
use Modules\AttendanceTracking\Application\Services\AttendanceDirectory;
use Modules\AttendanceTracking\Domain\Enums\ClockEventType;
use Modules\AttendanceTracking\Domain\Enums\CorrectionReason;
use Modules\AttendanceTracking\Domain\Enums\WorkMode;
use Modules\AttendanceTracking\Http\Controllers\Concerns\InteractsWithAttendance;
use Modules\AttendanceTracking\Http\Requests\ApproveCorrectionRequest;
use Modules\AttendanceTracking\Http\Requests\RejectCorrectionRequest;
use Modules\AttendanceTracking\Http\Requests\StoreCorrectionRequest;
use Modules\AttendanceTracking\Http\Resources\CorrectionResource;
use Modules\AttendanceTracking\Models\AttendanceCorrectionRequest;
use Modules\AttendanceTracking\Models\EmployeeAttendanceProfile;
use OpenApi\Attributes as OA;

/**
 * Correction requests (giustificativo di mancata timbratura): employees file them, the personnel office approves or rejects them.
 */
final class CorrectionController extends Controller
{
    use ApiResponse;
    use InteractsWithAttendance;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/attendance/corrections', operationId: 'attendanceCorrectionsIndex', summary: 'Correction requests: the own ones, or every one for the personnel office (status, employee_id filters)', security: self::SECURITY, tags: ['Attendance'], responses: [new OA\Response(response: 200, description: 'Corrections')])]
    public function index(AttendanceDirectory $directory): JsonResponse
    {
        $manager = Gate::allows('manage', EmployeeAttendanceProfile::class);
        $requested = request()->query('employee_id') === null ? null : (string) request()->query('employee_id');
        $employeeId = $manager ? $requested : (string) $directory->employeeOfUser(request()->user())->id;

        $page = AttendanceCorrectionRequest::query()->with('employee')
            ->when($employeeId !== null, static fn ($query) => $query->where('employee_id', $employeeId))
            ->when(request()->query('status') !== null, static fn ($query) => $query->where('status', (string) request()->query('status')))
            ->orderByDesc('work_date')->orderByDesc('created_at')
            ->paginate($this->perPage());

        return $this->paged($page, CorrectionResource::class);
    }

    #[OA\Post(path: '/api/v1/attendance/corrections', operationId: 'attendanceCorrectionsStore', summary: 'Justify a missing or wrong punch (the personnel office may file it for another employee)', security: self::SECURITY, tags: ['Attendance'], responses: [new OA\Response(response: 201, description: 'Correction request')])]
    public function store(StoreCorrectionRequest $request, AttendanceDirectory $directory, RequestAttendanceCorrectionAnomalyHandler $handler): JsonResponse
    {
        $employeeId = $this->employeeId($directory, $request->filled('employee_id') ? (string) $request->validated('employee_id') : null);
        $timestamp = $request->filled('requested_timestamp') ? CarbonImmutable::parse((string) $request->validated('requested_timestamp'), 'UTC') : null;

        $correction = $handler->handle(new RequestAttendanceCorrectionAnomalyCommand(
            employeeId: $employeeId,
            workDate: CarbonImmutable::parse((string) $request->validated('work_date'), 'UTC')->startOfDay(),
            eventType: ClockEventType::from((string) $request->validated('requested_event_type')),
            timestamp: $timestamp,
            durationMinutes: $request->filled('requested_duration_minutes') ? (int) $request->validated('requested_duration_minutes') : null,
            workMode: WorkMode::from((string) $request->validated('requested_work_mode')),
            reason: CorrectionReason::from((string) $request->validated('reason_code')),
            notes: $request->filled('notes') ? (string) $request->validated('notes') : null,
            requestedByUserId: $this->userId(),
            ipAddress: $request->ip(),
            userAgent: $request->userAgent(),
        ));

        return $this->createdResponse(new CorrectionResource($correction->load('employee')), $this->message('correction_requested'));
    }

    #[OA\Post(path: '/api/v1/attendance/corrections/{id}/approve', operationId: 'attendanceCorrectionsApprove', summary: 'Approve a correction request: the manual punch is written to the log', security: self::SECURITY, tags: ['Attendance'], responses: [new OA\Response(response: 200, description: 'Approved correction')])]
    public function approve(string $id, ApproveCorrectionRequest $request, ReviewAttendanceCorrectionHandler $handler): JsonResponse
    {
        Gate::authorize('update', AttendanceCorrectionRequest::query()->findOrFail($id));
        $correction = $handler->handle(new ReviewAttendanceCorrectionCommand($id, true, (string) $this->userId(), null, $request->ip(), $request->userAgent()));

        return $this->successResponse(new CorrectionResource($correction->load('employee')), $this->message('correction_approved'));
    }

    #[OA\Post(path: '/api/v1/attendance/corrections/{id}/reject', operationId: 'attendanceCorrectionsReject', summary: 'Reject a correction request with a reason', security: self::SECURITY, tags: ['Attendance'], responses: [new OA\Response(response: 200, description: 'Rejected correction')])]
    public function reject(string $id, RejectCorrectionRequest $request, ReviewAttendanceCorrectionHandler $handler): JsonResponse
    {
        Gate::authorize('update', AttendanceCorrectionRequest::query()->findOrFail($id));
        $correction = $handler->handle(new ReviewAttendanceCorrectionCommand($id, false, (string) $this->userId(), (string) $request->validated('rejection_reason'), $request->ip(), $request->userAgent()));

        return $this->successResponse(new CorrectionResource($correction->load('employee')), $this->message('correction_rejected'));
    }
}
