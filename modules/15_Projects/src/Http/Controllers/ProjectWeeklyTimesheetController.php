<?php

declare(strict_types=1);

namespace Modules\Projects\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;
use Modules\Projects\Commands\ApproveProjectTimesheetCommand;
use Modules\Projects\Commands\CopyPreviousWeekTimesheetCommand;
use Modules\Projects\Commands\LogTimesheetBatchCommand;
use Modules\Projects\Commands\RejectProjectTimesheetCommand;
use Modules\Projects\Commands\SubmitWeeklyTimesheetCommand;
use Modules\Projects\Contracts\LineManagerResolverInterface;
use Modules\Projects\Http\Requests\BulkApproveTimesheetRequest;
use Modules\Projects\Http\Requests\CopyPreviousWeekRequest;
use Modules\Projects\Http\Requests\ReconciliationQueryRequest;
use Modules\Projects\Http\Requests\RejectionRequest;
use Modules\Projects\Http\Requests\SaveTimesheetMatrixRequest;
use Modules\Projects\Http\Requests\SubmitWeeklyTimesheetRequest;
use Modules\Projects\Http\Requests\TimesheetWeekQueryRequest;
use Modules\Projects\Http\Requests\UnbilledHoursQueryRequest;
use Modules\Projects\Http\Resources\TimesheetPeriodResource;
use Modules\Projects\Models\ProjectTimesheet;
use Modules\Projects\Models\TimesheetPeriod;
use Modules\Projects\Policies\ProjectPolicy;
use Modules\Projects\Queries\GetManagerApprovalInboxQuery;
use Modules\Projects\Queries\GetUnbilledProjectHoursQuery;
use Modules\Projects\Queries\GetWeeklyTimesheetMatrixQuery;
use Modules\Projects\Queries\ReconcileAttendanceVsTimesheetQuery;
use Modules\Projects\Services\Timesheets\AttendanceReconciliationService;
use Modules\Projects\Services\Timesheets\ManagerApprovalInboxService;
use Modules\Projects\Services\Timesheets\TimesheetOptionsService;
use Modules\Projects\Services\Timesheets\UnbilledProjectHoursService;
use Modules\Projects\Services\Timesheets\WeeklyTimesheetMatrixService;
use Modules\Projects\Services\Timesheets\WeeklyTimesheetService;
use OpenApi\Attributes as OA;

/**
 * Weekly project timesheets (Mod 080): the grid of the week, submission, the two approval levels, the comparison with the
 * clocked attendance and the billing queue.
 */
final class ProjectWeeklyTimesheetController extends Controller
{
    public function __construct(
        private readonly WeeklyTimesheetService $weekly,
        private readonly WeeklyTimesheetMatrixService $matrix,
        private readonly AttendanceReconciliationService $reconciliation,
        private readonly ManagerApprovalInboxService $inbox,
        private readonly UnbilledProjectHoursService $unbilled,
        private readonly TimesheetOptionsService $options,
        private readonly ProjectPolicy $projects,
        private readonly LineManagerResolverInterface $lineManagers,
    ) {}

    /**
     * Pickers of the timesheet and expense screens: open projects with WBS nodes and tickets, activities, currencies.
     */
    #[OA\Get(path: '/api/v1/projects/timesheets/options', operationId: 'projectsTimesheetOptions', summary: 'Timesheet and expense pickers', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Projects'],
        responses: [new OA\Response(response: 200, description: 'Options')])]
    public function options(): JsonResponse
    {
        return response()->json(['data' => $this->options->handle()]);
    }

    /**
     * The weekly grid of the caller (or, for managers, of another employee).
     */
    #[OA\Get(path: '/api/v1/projects/timesheets/matrix', operationId: 'projectsTimesheetMatrix', summary: 'Weekly timesheet matrix', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Projects'],
        parameters: [
            new OA\Parameter(name: 'week', in: 'query', required: true, schema: new OA\Schema(type: 'string', example: '2026-W49')),
            new OA\Parameter(name: 'employee_id', in: 'query', required: false, schema: new OA\Schema(type: 'string', format: 'uuid')),
        ],
        responses: [new OA\Response(response: 200, description: 'Weekly matrix'), new OA\Response(response: 403, description: 'Not allowed to read this employee')])]
    public function showMatrix(TimesheetWeekQueryRequest $request): JsonResponse
    {
        $employeeId = $this->employeeFor($request, $request->validated('employee_id'));

        return response()->json(['data' => $this->matrix->handle(new GetWeeklyTimesheetMatrixQuery($employeeId, (string) $request->validated('week')))]);
    }

    /**
     * Saves the whole grid of the caller's week.
     */
    #[OA\Put(path: '/api/v1/projects/timesheets/matrix', operationId: 'projectsTimesheetMatrixSave', summary: 'Save the weekly timesheet matrix', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Projects'],
        requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(ref: '#/components/schemas/ProjectsSaveTimesheetMatrixRequest')),
        responses: [new OA\Response(response: 200, description: 'Saved matrix'), new OA\Response(response: 409, description: 'The week is locked'), new OA\Response(response: 422, description: 'Validation error')])]
    public function saveMatrix(SaveTimesheetMatrixRequest $request): JsonResponse
    {
        $data = $request->validated();
        $me = $this->me($request);

        $this->weekly->logBatch(new LogTimesheetBatchCommand($me, $data['week_iso'], $data['rows'], $me));

        return response()->json(['message' => 'Timesheet saved', 'data' => $this->matrix->handle(new GetWeeklyTimesheetMatrixQuery($me, $data['week_iso']))]);
    }

    /**
     * Clones the rows (and optionally the hours) of the previous week.
     */
    #[OA\Post(path: '/api/v1/projects/timesheets/matrix/copy-previous', operationId: 'projectsTimesheetMatrixCopyPrevious', summary: 'Copy the previous week', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Projects'],
        requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(ref: '#/components/schemas/ProjectsCopyPreviousWeekRequest')),
        responses: [new OA\Response(response: 200, description: 'Matrix with the copied rows'), new OA\Response(response: 409, description: 'The week is locked')])]
    public function copyPrevious(CopyPreviousWeekRequest $request): JsonResponse
    {
        $me = $this->me($request);
        $week = (string) $request->validated('week_iso');

        $this->weekly->copyPreviousWeek(new CopyPreviousWeekTimesheetCommand($me, $week, (bool) $request->validated('include_hours', false), $me));

        return response()->json(['data' => $this->matrix->handle(new GetWeeklyTimesheetMatrixQuery($me, $week))]);
    }

    /**
     * Sends the caller's week for approval.
     */
    #[OA\Post(path: '/api/v1/projects/timesheets/periods/submit', operationId: 'projectsTimesheetPeriodSubmit', summary: 'Submit the weekly timesheet', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Projects'],
        requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(ref: '#/components/schemas/ProjectsSubmitWeeklyTimesheetRequest')),
        responses: [new OA\Response(response: 200, description: 'Submitted period'), new OA\Response(response: 422, description: 'Nothing to submit or discrepancy not acknowledged')])]
    public function submit(SubmitWeeklyTimesheetRequest $request): JsonResponse
    {
        $data = $request->validated();
        $me = $this->me($request);

        $period = $this->weekly->submit(new SubmitWeeklyTimesheetCommand($me, $data['week_iso'], (bool) ($data['acknowledge_discrepancy'] ?? false), $data['discrepancy_note'] ?? null, $me));

        return response()->json(['message' => 'Timesheet submitted', 'data' => ['period' => new TimesheetPeriodResource($period)]]);
    }

    /**
     * Line manager: approves several weeks.
     */
    #[OA\Post(path: '/api/v1/projects/timesheets/periods/approve', operationId: 'projectsTimesheetPeriodsApprove', summary: 'Approve weekly timesheets (line manager)', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Projects'],
        requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(ref: '#/components/schemas/ProjectsBulkApproveTimesheetRequest')),
        responses: [new OA\Response(response: 200, description: 'Number of weeks approved'), new OA\Response(response: 403, description: 'Not allowed')])]
    public function approvePeriods(BulkApproveTimesheetRequest $request): JsonResponse
    {
        $ids = array_values((array) $request->validated('period_ids', []));

        foreach (TimesheetPeriod::query()->whereIn('id', $ids)->get() as $period) {
            Gate::authorize('approve', $period);
        }

        $approved = $this->weekly->approve(new ApproveProjectTimesheetCommand(ApproveProjectTimesheetCommand::LineManager, $ids, $this->me($request)));

        return response()->json(['data' => ['approved' => $approved]]);
    }

    /**
     * Line manager: approves one week.
     */
    #[OA\Post(path: '/api/v1/projects/timesheets/periods/{periodId}/approve', operationId: 'projectsTimesheetPeriodApprove', summary: 'Approve a weekly timesheet (line manager)', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Projects'],
        parameters: [new OA\Parameter(name: 'periodId', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        responses: [new OA\Response(response: 200, description: 'Period'), new OA\Response(response: 403, description: 'Not allowed'), new OA\Response(response: 409, description: 'The week is not submitted')])]
    public function approvePeriod(string $periodId, Request $request): JsonResponse
    {
        $period = TimesheetPeriod::query()->findOrFail($periodId);
        Gate::authorize('approve', $period);

        if ($this->weekly->approve(new ApproveProjectTimesheetCommand(ApproveProjectTimesheetCommand::LineManager, [$period->id], $this->me($request))) === 0) {
            abort(409, __('projects_errors.weekly.approve_only_submitted', ['status' => $period->status]));
        }

        return response()->json(['data' => new TimesheetPeriodResource($period->refresh())]);
    }

    /**
     * Line manager: sends one week back to the employee.
     */
    #[OA\Post(path: '/api/v1/projects/timesheets/periods/{periodId}/reject', operationId: 'projectsTimesheetPeriodReject', summary: 'Reject a weekly timesheet (line manager)', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Projects'],
        parameters: [new OA\Parameter(name: 'periodId', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(ref: '#/components/schemas/ProjectsRejectionRequest')),
        responses: [new OA\Response(response: 200, description: 'Period'), new OA\Response(response: 403, description: 'Not allowed'), new OA\Response(response: 409, description: 'The week is not submitted')])]
    public function rejectPeriod(string $periodId, RejectionRequest $request): JsonResponse
    {
        $period = TimesheetPeriod::query()->findOrFail($periodId);
        Gate::authorize('reject', $period);

        $period = $this->weekly->reject(new RejectProjectTimesheetCommand(ApproveProjectTimesheetCommand::LineManager, (string) $period->id, (string) $request->validated('reason'), $this->me($request)));

        return response()->json(['data' => new TimesheetPeriodResource($period)]);
    }

    /**
     * Managers: locks an approved week.
     */
    #[OA\Post(path: '/api/v1/projects/timesheets/periods/{periodId}/lock', operationId: 'projectsTimesheetPeriodLock', summary: 'Lock an approved weekly timesheet', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Projects'],
        parameters: [new OA\Parameter(name: 'periodId', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        responses: [new OA\Response(response: 200, description: 'Locked period'), new OA\Response(response: 409, description: 'The week is not approved')])]
    public function lockPeriod(string $periodId): JsonResponse
    {
        $period = TimesheetPeriod::query()->findOrFail($periodId);
        Gate::authorize('lock', $period);

        return response()->json(['data' => new TimesheetPeriodResource($this->weekly->lock($period))]);
    }

    /**
     * Project manager: approves several entries.
     */
    #[OA\Post(path: '/api/v1/projects/timesheets/entries/pm-approve', operationId: 'projectsTimesheetEntriesPmApprove', summary: 'Approve timesheet entries (project manager)', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Projects'],
        requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(ref: '#/components/schemas/ProjectsBulkApproveTimesheetRequest')),
        responses: [new OA\Response(response: 200, description: 'Number of entries approved'), new OA\Response(response: 403, description: 'Not allowed')])]
    public function approveEntries(BulkApproveTimesheetRequest $request): JsonResponse
    {
        $ids = array_values((array) $request->validated('entry_ids', []));

        foreach (ProjectTimesheet::query()->whereIn('id', $ids)->get() as $entry) {
            Gate::authorize('approve', $entry);
        }

        $approved = $this->weekly->approve(new ApproveProjectTimesheetCommand(ApproveProjectTimesheetCommand::ProjectManager, $ids, $this->me($request)));

        return response()->json(['data' => ['approved' => $approved]]);
    }

    /**
     * Project manager: approves one entry.
     */
    #[OA\Post(path: '/api/v1/projects/timesheets/entries/{entryId}/pm-approve', operationId: 'projectsTimesheetEntryPmApprove', summary: 'Approve a timesheet entry (project manager)', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Projects'],
        parameters: [new OA\Parameter(name: 'entryId', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        responses: [new OA\Response(response: 200, description: 'Number of entries approved'), new OA\Response(response: 403, description: 'Not allowed'), new OA\Response(response: 409, description: 'The entry is not submitted')])]
    public function approveEntry(string $entryId, Request $request): JsonResponse
    {
        $entry = ProjectTimesheet::query()->whereKey($entryId)->whereNotNull('timesheet_period_id')->firstOrFail();
        Gate::authorize('approve', $entry);

        if ($this->weekly->approve(new ApproveProjectTimesheetCommand(ApproveProjectTimesheetCommand::ProjectManager, [$entry->id], $this->me($request))) === 0) {
            abort(409, __('projects_errors.timesheet.approve_only_submitted', ['status' => $entry->status]));
        }

        return response()->json(['data' => ['approved' => 1]]);
    }

    /**
     * Project manager: rejects an entry; the whole week goes back to the employee.
     */
    #[OA\Post(path: '/api/v1/projects/timesheets/entries/{entryId}/pm-reject', operationId: 'projectsTimesheetEntryPmReject', summary: 'Reject a timesheet entry (project manager)', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Projects'],
        parameters: [new OA\Parameter(name: 'entryId', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(ref: '#/components/schemas/ProjectsRejectionRequest')),
        responses: [new OA\Response(response: 200, description: 'Period'), new OA\Response(response: 403, description: 'Not allowed'), new OA\Response(response: 409, description: 'The entry is not submitted')])]
    public function rejectEntry(string $entryId, RejectionRequest $request): JsonResponse
    {
        $entry = ProjectTimesheet::query()->whereKey($entryId)->whereNotNull('timesheet_period_id')->firstOrFail();
        Gate::authorize('reject', $entry);

        $period = $this->weekly->reject(new RejectProjectTimesheetCommand(ApproveProjectTimesheetCommand::ProjectManager, (string) $entry->id, (string) $request->validated('reason'), $this->me($request)));

        return response()->json(['data' => new TimesheetPeriodResource($period)]);
    }

    /**
     * Attendance against project hours, day by day and week by week.
     */
    #[OA\Get(path: '/api/v1/projects/timesheets/reconciliation', operationId: 'projectsTimesheetReconciliation', summary: 'Reconcile attendance with timesheets', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Projects'],
        parameters: [
            new OA\Parameter(name: 'from', in: 'query', required: true, schema: new OA\Schema(type: 'string', format: 'date')),
            new OA\Parameter(name: 'to', in: 'query', required: true, schema: new OA\Schema(type: 'string', format: 'date')),
            new OA\Parameter(name: 'employee_id', in: 'query', required: false, schema: new OA\Schema(type: 'string', format: 'uuid')),
        ],
        responses: [new OA\Response(response: 200, description: 'Reconciliation'), new OA\Response(response: 403, description: 'Not allowed to read this employee')])]
    public function reconciliation(ReconciliationQueryRequest $request): JsonResponse
    {
        $employeeId = $this->employeeFor($request, $request->validated('employee_id'));

        return response()->json(['data' => $this->reconciliation->handle(new ReconcileAttendanceVsTimesheetQuery($employeeId, (string) $request->validated('from'), (string) $request->validated('to')))]);
    }

    /**
     * Approved billable hours and expense lines that wait for invoicing, for the billing queue.
     */
    #[OA\Get(path: '/api/v1/projects/timesheets/unbilled', operationId: 'projectsTimesheetUnbilled', summary: 'Unbilled project hours and expenses', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Projects'],
        parameters: [
            new OA\Parameter(name: 'project_id', in: 'query', required: false, schema: new OA\Schema(type: 'string', format: 'uuid')),
            new OA\Parameter(name: 'up_to', in: 'query', required: false, schema: new OA\Schema(type: 'string', format: 'date')),
        ],
        responses: [new OA\Response(response: 200, description: 'Billing queue'), new OA\Response(response: 403, description: 'Not allowed')])]
    public function unbilled(UnbilledHoursQueryRequest $request): JsonResponse
    {
        abort_unless($this->projects->isManager($request->user()), 403);
        $filters = $request->validated();

        return response()->json(['data' => $this->unbilled->handle(new GetUnbilledProjectHoursQuery($filters['project_id'] ?? null, $filters['up_to'] ?? null))]);
    }

    /**
     * What waits for the decision of the caller: project entries and weekly timesheets with expense reports.
     */
    #[OA\Get(path: '/api/v1/projects/timesheets/approvals/inbox', operationId: 'projectsTimesheetApprovalInbox', summary: 'Manager approval inbox', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Projects'],
        parameters: [new OA\Parameter(name: 'scope', in: 'query', required: false, schema: new OA\Schema(type: 'string', enum: ['pm', 'line_manager', 'all']))],
        responses: [new OA\Response(response: 200, description: 'Inbox')])]
    public function approvalInbox(Request $request): JsonResponse
    {
        $scope = (string) $request->query('scope', GetManagerApprovalInboxQuery::ScopeAll);
        $scope = in_array($scope, [GetManagerApprovalInboxQuery::ScopeProjectManager, GetManagerApprovalInboxQuery::ScopeLineManager], true) ? $scope : GetManagerApprovalInboxQuery::ScopeAll;

        return response()->json(['data' => $this->inbox->handle(new GetManagerApprovalInboxQuery($this->me($request), $scope), $request->user())]);
    }

    private function me(Request $request): string
    {
        return (string) $request->user()?->getKey();
    }

    /**
     * The employee whose data the caller reads: themselves, or (managers and line managers) someone else.
     */
    private function employeeFor(Request $request, mixed $requested): string
    {
        $me = $this->me($request);

        if (! is_string($requested) || $requested === '' || $requested === $me) {
            return $me;
        }

        abort_unless($this->projects->isManager($request->user()) || $this->lineManagers->lineManagerUserId($requested) === $me, 403);

        return $requested;
    }
}
