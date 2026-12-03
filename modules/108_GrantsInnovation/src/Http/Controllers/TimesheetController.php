<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\GrantsInnovation\Application\Commands\ComputeRdPersonnelHourlyCostAndPreventDoubleFundingCommand;
use Modules\GrantsInnovation\Application\Services\TimesheetService;
use Modules\GrantsInnovation\Http\Controllers\Concerns\InteractsWithGrants;
use Modules\GrantsInnovation\Http\Requests\MatrixRequest;
use Modules\GrantsInnovation\Http\Requests\SaveTimesheetRequest;
use Modules\GrantsInnovation\Http\Requests\SignTimesheetRequest;
use Modules\GrantsInnovation\Http\Resources\TimesheetResource;
use Modules\GrantsInnovation\Models\RdInnosuisseTimesheet;
use OpenApi\Attributes as OA;

/**
 * R&D and Innosuisse timesheets: booking with the real hourly cost and the anti double funding guard, the monthly matrix, submission, dual digital
 * signature and certification.
 */
final class TimesheetController extends Controller
{
    use ApiResponse;
    use InteractsWithGrants;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/grants/timesheets', operationId: 'grantsTimesheetsIndex', summary: 'Timesheets (filters: project_id, employee_id, status, period_year, period_month, contribution_type)', security: self::SECURITY, tags: ['Grants'], responses: [new OA\Response(response: 200, description: 'Timesheets')])]
    public function index(TimesheetService $service): JsonResponse
    {
        Gate::authorize('viewAny', RdInnosuisseTimesheet::class);

        return $this->paged($service->paginate($this->filters(), $this->perPage()), TimesheetResource::class);
    }

    #[OA\Get(path: '/api/v1/grants/timesheets/matrix', operationId: 'grantsTimesheetsMatrix', summary: 'Monthly matrix of a project: hours, real hourly cost, Innosuisse cap, attendance usage per employee', security: self::SECURITY, tags: ['Grants'], responses: [new OA\Response(response: 200, description: 'Matrix')])]
    public function matrix(MatrixRequest $request, TimesheetService $service): JsonResponse
    {
        Gate::authorize('viewAny', RdInnosuisseTimesheet::class);
        $data = $request->validated();

        return $this->successResponse($service->matrix((string) $data['project_id'], (int) $data['year'], (int) $data['month']), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/grants/timesheets', operationId: 'grantsTimesheetsStore', summary: 'Book hours: computes the hourly cost from the payroll, applies the Innosuisse cap and blocks over-booking of the attendance', security: self::SECURITY, tags: ['Grants'], responses: [new OA\Response(response: 201, description: 'Timesheet')])]
    public function store(SaveTimesheetRequest $request, ComputeRdPersonnelHourlyCostAndPreventDoubleFundingCommand $command): JsonResponse
    {
        Gate::authorize('create', RdInnosuisseTimesheet::class);
        $data = $request->validated();

        return $this->createdResponse(new TimesheetResource($command->handle((string) $data['project_id'], $data, $this->userId())), $this->message('timesheet_saved'));
    }

    #[OA\Get(path: '/api/v1/grants/timesheets/{id}', operationId: 'grantsTimesheetsShow', summary: 'A timesheet', security: self::SECURITY, tags: ['Grants'], responses: [new OA\Response(response: 200, description: 'Timesheet')])]
    public function show(string $id, TimesheetService $service): JsonResponse
    {
        $sheet = $service->find($id);
        Gate::authorize('view', $sheet);

        return $this->successResponse(new TimesheetResource($sheet), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/grants/timesheets/{id}', operationId: 'grantsTimesheetsUpdate', summary: 'Change the hours of a timesheet (resets it to draft)', security: self::SECURITY, tags: ['Grants'], responses: [new OA\Response(response: 200, description: 'Timesheet')])]
    public function update(SaveTimesheetRequest $request, string $id, TimesheetService $service, ComputeRdPersonnelHourlyCostAndPreventDoubleFundingCommand $command): JsonResponse
    {
        Gate::authorize('update', $service->find($id));
        $data = $request->validated();

        return $this->successResponse(new TimesheetResource($command->handle((string) $data['project_id'], $data, $this->userId(), $id)), $this->message('timesheet_saved'));
    }

    #[OA\Delete(path: '/api/v1/grants/timesheets/{id}', operationId: 'grantsTimesheetsDestroy', summary: 'Delete a timesheet that is not signed', security: self::SECURITY, tags: ['Grants'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, TimesheetService $service): JsonResponse
    {
        Gate::authorize('delete', $service->find($id));
        $service->delete($id);

        return $this->successResponse(null, $this->message('timesheet_deleted'));
    }

    #[OA\Post(path: '/api/v1/grants/timesheets/{id}/submit', operationId: 'grantsTimesheetsSubmit', summary: 'Submit a draft timesheet for the signatures', security: self::SECURITY, tags: ['Grants'], responses: [new OA\Response(response: 200, description: 'Timesheet')])]
    public function submit(string $id, TimesheetService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new TimesheetResource($service->submit($id)), $this->message('timesheet_submitted'));
    }

    #[OA\Post(path: '/api/v1/grants/timesheets/{id}/sign', operationId: 'grantsTimesheetsSign', summary: 'Digital signature (researcher first, then technical / project manager) with the integrity hash', security: self::SECURITY, tags: ['Grants'], responses: [new OA\Response(response: 200, description: 'Timesheet')])]
    public function sign(SignTimesheetRequest $request, string $id, TimesheetService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new TimesheetResource($service->sign($id, (string) $request->validated('role'), (string) $this->userId())), $this->message('timesheet_signed'));
    }

    #[OA\Post(path: '/api/v1/grants/timesheets/{id}/certify', operationId: 'grantsTimesheetsCertify', summary: 'Certify a timesheet signed by both parties', security: self::SECURITY, tags: ['Grants'], responses: [new OA\Response(response: 200, description: 'Timesheet')])]
    public function certify(string $id, TimesheetService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new TimesheetResource($service->certify($id)), $this->message('timesheet_certified'));
    }
}
