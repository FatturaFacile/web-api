<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Carbon\CarbonImmutable;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\AttendanceTracking\Application\Commands\ApproveOvertimeAndCloseMonthlyAttendanceCommand;
use Modules\AttendanceTracking\Application\Handlers\ApproveOvertimeAndCloseMonthlyAttendanceHandler;
use Modules\AttendanceTracking\Application\Handlers\GetEmployeeMonthlyTimesheetHandler;
use Modules\AttendanceTracking\Application\Handlers\GetEmployeeTimeBankStatusHandler;
use Modules\AttendanceTracking\Application\Handlers\ValidateDailyTimesheetHandler;
use Modules\AttendanceTracking\Application\Queries\GetEmployeeMonthlyTimesheetQuery;
use Modules\AttendanceTracking\Application\Queries\GetEmployeeTimeBankStatusQuery;
use Modules\AttendanceTracking\Application\Services\AttendanceDirectory;
use Modules\AttendanceTracking\Domain\Enums\OvertimeCompensationMode;
use Modules\AttendanceTracking\Http\Controllers\Concerns\InteractsWithAttendance;
use Modules\AttendanceTracking\Http\Requests\MonthlyCloseRequest;
use Modules\AttendanceTracking\Http\Requests\PeriodQueryRequest;
use Modules\AttendanceTracking\Http\Requests\ValidateTimesheetRequest;
use Modules\AttendanceTracking\Http\Resources\MonthlyTimesheetResource;
use Modules\AttendanceTracking\Http\Resources\TimeBankStatusResource;
use Modules\AttendanceTracking\Http\Resources\TimesheetResource;
use Modules\AttendanceTracking\Models\DailyAttendanceTimesheet;
use OpenApi\Attributes as OA;

/**
 * The monthly timesheet grid, the time bank, the acknowledgement of a day with anomalies and the monthly close for payroll.
 */
final class TimesheetController extends Controller
{
    use ApiResponse;
    use InteractsWithAttendance;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/attendance/timesheets/monthly', operationId: 'attendanceTimesheetsMonthly', summary: 'Monthly timesheet grid of an employee (year, month, employee_id for the personnel office)', security: self::SECURITY, tags: ['Attendance'], responses: [new OA\Response(response: 200, description: 'Monthly timesheet')])]
    public function monthly(PeriodQueryRequest $request, AttendanceDirectory $directory, GetEmployeeMonthlyTimesheetHandler $handler): JsonResponse
    {
        $employeeId = $this->employeeId($directory, $request->filled('employee_id') ? (string) $request->validated('employee_id') : null);
        $today = CarbonImmutable::now();
        $query = new GetEmployeeMonthlyTimesheetQuery($employeeId, (int) ($request->validated('year') ?? $today->year), (int) ($request->validated('month') ?? $today->month));

        return $this->successResponse(new MonthlyTimesheetResource($handler->handle($query)), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/attendance/time-bank/{employeeId}', operationId: 'attendanceTimeBank', summary: 'Time bank (Gleitzeit / banca ore, Ueberzeit balance, postings, telework quota); "me" is the signed-in employee', security: self::SECURITY, tags: ['Attendance'], responses: [new OA\Response(response: 200, description: 'Time bank')])]
    public function timeBank(string $employeeId, AttendanceDirectory $directory, GetEmployeeTimeBankStatusHandler $handler): JsonResponse
    {
        $resolved = $this->employeeId($directory, $employeeId === 'me' ? null : $employeeId);

        return $this->successResponse(new TimeBankStatusResource($handler->handle(new GetEmployeeTimeBankStatusQuery($resolved))), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/attendance/timesheets/{id}/validate', operationId: 'attendanceTimesheetsValidate', summary: 'Acknowledge a day with anomalies so the month can be closed', security: self::SECURITY, tags: ['Attendance'], responses: [new OA\Response(response: 200, description: 'Timesheet validated')])]
    public function validateDay(string $id, ValidateTimesheetRequest $request, ValidateDailyTimesheetHandler $handler): JsonResponse
    {
        Gate::authorize('update', DailyAttendanceTimesheet::query()->findOrFail($id));

        return $this->successResponse(new TimesheetResource($handler->handle($id, (string) $this->userId(), $request->filled('note') ? (string) $request->validated('note') : null)), $this->message('timesheet_validated'));
    }

    #[OA\Post(path: '/api/v1/attendance/timesheets/monthly-close', operationId: 'attendanceTimesheetsMonthlyClose', summary: 'Approve the overtime, split it between time bank and payroll and lock the month for payroll', security: self::SECURITY, tags: ['Attendance'], responses: [new OA\Response(response: 200, description: 'Closed and blocked employees')])]
    public function monthlyClose(MonthlyCloseRequest $request, ApproveOvertimeAndCloseMonthlyAttendanceHandler $handler): JsonResponse
    {
        $allocations = [];

        foreach ((array) $request->validated('allocations', []) as $allocation) {
            $allocations[(string) $allocation['employee_id']] = [
                'mode' => OvertimeCompensationMode::from((string) $allocation['mode']),
                'approved_minutes' => isset($allocation['approved_minutes']) ? (int) $allocation['approved_minutes'] : null,
            ];
        }

        $result = $handler->handle(new ApproveOvertimeAndCloseMonthlyAttendanceCommand(
            year: (int) $request->validated('year'),
            month: (int) $request->validated('month'),
            closedByUserId: (string) $this->userId(),
            employeeIds: $request->filled('employee_ids') ? array_map('strval', (array) $request->validated('employee_ids')) : null,
            defaultMode: OvertimeCompensationMode::tryFrom((string) $request->validated('default_mode', '')) ?? OvertimeCompensationMode::TimeBankGleitzeit,
            allocations: $allocations,
        ));

        return $this->successResponse($result, $this->message($result['blocked'] === [] ? 'month_closed' : 'month_closed_partially'));
    }
}
