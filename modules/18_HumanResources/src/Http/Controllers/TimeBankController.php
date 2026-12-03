<?php

declare(strict_types=1);

namespace Modules\HumanResources\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Modules\HumanResources\Http\Requests\TimeBank\AdjustTimeBankRequest;
use Modules\HumanResources\Http\Requests\TimeBank\ConvertOvertimeTimeBankRequest;
use Modules\HumanResources\Http\Requests\TimeBank\ListTimeBankRequest;
use Modules\HumanResources\Http\Requests\TimeBank\OpeningTimeBankRequest;
use Modules\HumanResources\Http\Requests\TimeBank\TimeBankSettingsRequest;
use Modules\HumanResources\Http\Requests\TimeBank\TimeOffTimeBankRequest;
use Modules\HumanResources\Http\Resources\TimeBankEntryResource;
use Modules\HumanResources\Models\TimeClockEvent;
use Modules\HumanResources\Services\TimeTracking\TimeBankService;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\Response;

/**
 * The time bank (banca ore): the employee is the user, as in the working time recording. Everybody reads their own
 * balance and ledger, the owners and administrators of the tenant read and change those of the others
 * (TimeTrackingPolicy). Writes into a closed month answer 409.
 */
final class TimeBankController extends Controller
{
    use ApiResponse;

    public function __construct(private readonly TimeBankService $bank, private readonly TenantContext $tenantContext) {}

    #[OA\Get(path: '/api/v1/hr/time-bank/balance', operationId: 'hrTimeBankBalance', summary: 'Time bank balance', description: 'Balance in minutes at today, minus expired credits, with the credits about to expire and the cap and expiry rules. Query: employee_id (a user id; the authenticated user by default).', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['HR Time & Attendance'], responses: [new OA\Response(response: 200, description: 'The balance')])]
    public function balance(ListTimeBankRequest $request): JsonResponse
    {
        $employeeId = $this->employeeId($request);
        $this->authorize('viewRecords', [TimeClockEvent::class, $employeeId]);
        $this->employee($employeeId);

        return $this->successResponse(['employee_id' => $employeeId, ...$this->bank->balance($employeeId)]);
    }

    #[OA\Get(path: '/api/v1/hr/time-bank/ledger', operationId: 'hrTimeBankLedger', summary: 'Time bank ledger', description: 'Append-only lines, newest first. Query: employee_id, from, to.', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['HR Time & Attendance'], responses: [new OA\Response(response: 200, description: 'The ledger')])]
    public function ledger(ListTimeBankRequest $request): JsonResponse
    {
        $employeeId = $this->employeeId($request);
        $this->authorize('viewRecords', [TimeClockEvent::class, $employeeId]);
        $this->employee($employeeId);

        return $this->successResponse(TimeBankEntryResource::collection($this->bank->ledger($employeeId, $request->validated('from'), $request->validated('to'))));
    }

    #[OA\Post(path: '/api/v1/hr/time-bank/adjustments', operationId: 'hrTimeBankAdjust', summary: 'Manual adjustment of the time bank', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['HR Time & Attendance'], responses: [new OA\Response(response: 201, description: 'The ledger line'), new OA\Response(response: 409, description: 'Closed month')])]
    public function adjust(AdjustTimeBankRequest $request): JsonResponse
    {
        $this->authorize('manage', TimeClockEvent::class);
        $employeeId = (string) $request->validated('employee_id');
        $this->employee($employeeId);
        $date = $request->validated('date') === null ? CarbonImmutable::today() : CarbonImmutable::parse((string) $request->validated('date'));

        return $this->successResponse(new TimeBankEntryResource($this->bank->adjust($this->actor($request), $employeeId, (int) $request->validated('minutes'), $date, (string) $request->validated('reason'))), statusCode: Response::HTTP_CREATED);
    }

    #[OA\Post(path: '/api/v1/hr/time-bank/opening-balance', operationId: 'hrTimeBankOpening', summary: 'Opening balance of the time bank', description: 'Allowed once per employee.', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['HR Time & Attendance'], responses: [new OA\Response(response: 201, description: 'The ledger line')])]
    public function opening(OpeningTimeBankRequest $request): JsonResponse
    {
        $this->authorize('manage', TimeClockEvent::class);
        $employeeId = (string) $request->validated('employee_id');
        $this->employee($employeeId);

        return $this->successResponse(new TimeBankEntryResource($this->bank->openingBalance(
            $this->actor($request), $employeeId, (int) $request->validated('minutes'), CarbonImmutable::parse((string) $request->validated('as_of')), (string) $request->validated('reason'),
        )), statusCode: Response::HTTP_CREATED);
    }

    #[OA\Post(path: '/api/v1/hr/time-bank/conversions', operationId: 'hrTimeBankConvertOvertime', summary: 'Convert the overtime of a month into time off credits', description: 'Only the overtime rules flagged time_bank_eligible are converted, with their credit percent; the cap of the employee limits the credit. Idempotent per month and rule.', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['HR Time & Attendance'], responses: [new OA\Response(response: 200, description: 'The conversion result')])]
    public function convert(ConvertOvertimeTimeBankRequest $request): JsonResponse
    {
        $this->authorize('manage', TimeClockEvent::class);
        $employee = $this->employee((string) $request->validated('employee_id'));
        $result = $this->bank->convertOvertime($this->actor($request), $employee, (string) $request->validated('month'));

        return $this->successResponse([...$result, 'entries' => TimeBankEntryResource::collection($result['entries'])->resolve()]);
    }

    #[OA\Post(path: '/api/v1/hr/time-bank/time-off', operationId: 'hrTimeBankTimeOff', summary: 'Take time off from the time bank', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['HR Time & Attendance'], responses: [new OA\Response(response: 201, description: 'The debit line'), new OA\Response(response: 422, description: 'Insufficient balance')])]
    public function timeOff(TimeOffTimeBankRequest $request): JsonResponse
    {
        $this->authorize('manage', TimeClockEvent::class);
        $employeeId = (string) $request->validated('employee_id');
        $this->employee($employeeId);

        return $this->successResponse(new TimeBankEntryResource($this->bank->takeTimeOff(
            $this->actor($request), $employeeId, CarbonImmutable::parse((string) $request->validated('date')), (int) $request->validated('minutes'), $request->validated('reason'),
        )), statusCode: Response::HTTP_CREATED);
    }

    #[OA\Put(path: '/api/v1/hr/time-bank/settings/{employeeId}', operationId: 'hrTimeBankSettings', summary: 'Cap and credit lifetime of the time bank of an employee', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['HR Time & Attendance'], parameters: [new OA\Parameter(name: 'employeeId', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'The settings')])]
    public function settings(TimeBankSettingsRequest $request, string $employeeId): JsonResponse
    {
        $this->authorize('manage', TimeClockEvent::class);
        $this->employee($employeeId);
        $this->bank->saveSettings($employeeId, $request->validated('cap_minutes'), $request->validated('expiry_months'));

        return $this->successResponse(['employee_id' => $employeeId, ...$this->bank->balance($employeeId)]);
    }

    private function actor(Request $request): User
    {
        /** @var User $user */
        $user = $request->user();

        return $user;
    }

    private function employeeId(Request $request): string
    {
        return (string) ($request->input('employee_id') ?? $this->actor($request)->id);
    }

    private function employee(string $employeeId): User
    {
        $employee = User::query()->find($employeeId);

        abort_unless($employee !== null && $employee->belongsToTenant((string) $this->tenantContext->getTenantId()), 404);

        return $employee;
    }
}
