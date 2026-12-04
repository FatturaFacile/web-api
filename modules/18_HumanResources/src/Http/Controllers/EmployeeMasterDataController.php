<?php

declare(strict_types=1);

namespace Modules\HumanResources\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Modules\HumanResources\Http\Requests\MasterData\EmployeeStatusPeriodRequest;
use Modules\HumanResources\Http\Requests\MasterData\SaveEmergencyContactRequest;
use Modules\HumanResources\Http\Requests\MasterData\SaveResidencePermitRequest;
use Modules\HumanResources\Http\Resources\EmergencyContactResource;
use Modules\HumanResources\Http\Resources\EmployeeResource;
use Modules\HumanResources\Http\Resources\ResidencePermitResource;
use Modules\HumanResources\Models\Employee;
use Modules\HumanResources\Models\EmployeeEmergencyContact;
use Modules\HumanResources\Models\EmployeeResidencePermit;
use Modules\HumanResources\Services\EmployeeLifecycleService;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\Response;

/**
 * Employee master data of issue #170: emergency contacts, residence permits of non-EU employees, and the status periods
 * (suspension, parental leave) with their transition rules. Module access (hr) is checked by the route middleware.
 */
final class EmployeeMasterDataController extends Controller
{
    use ApiResponse;

    public function __construct(private readonly TenantContext $tenantContext, private readonly EmployeeLifecycleService $lifecycle) {}

    #[OA\Get(path: '/api/v1/hr/employees/{id}/emergency-contacts', operationId: 'listHrEmergencyContacts', summary: 'Emergency contacts of an employee, by priority', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['HR Employees'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'The contacts')])]
    public function contacts(string $id): JsonResponse
    {
        return $this->successResponse(EmergencyContactResource::collection($this->employee($id)->emergencyContacts));
    }

    #[OA\Post(path: '/api/v1/hr/employees/{id}/emergency-contacts', operationId: 'createHrEmergencyContact', summary: 'Add an emergency contact', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['HR Employees'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 201, description: 'The contact')])]
    public function storeContact(SaveEmergencyContactRequest $request, string $id): JsonResponse
    {
        $employee = $this->employee($id);
        $data = $request->validated();
        $data['priority'] ??= ((int) $employee->emergencyContacts()->max('priority')) + 1;

        $contact = EmployeeEmergencyContact::create([...$data, 'tenant_id' => $employee->tenant_id, 'employee_id' => $employee->id, 'created_by' => $request->user()?->id]);

        return $this->successResponse(new EmergencyContactResource($contact), statusCode: Response::HTTP_CREATED);
    }

    #[OA\Put(path: '/api/v1/hr/employees/{id}/emergency-contacts/{contactId}', operationId: 'updateHrEmergencyContact', summary: 'Change an emergency contact', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['HR Employees'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid')), new OA\Parameter(name: 'contactId', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'The contact')])]
    public function updateContact(SaveEmergencyContactRequest $request, string $id, string $contactId): JsonResponse
    {
        $contact = $this->employee($id)->emergencyContacts()->findOrFail($contactId);
        $contact->fill([...$request->validated(), 'updated_by' => $request->user()?->id])->save();

        return $this->successResponse(new EmergencyContactResource($contact));
    }

    #[OA\Delete(path: '/api/v1/hr/employees/{id}/emergency-contacts/{contactId}', operationId: 'deleteHrEmergencyContact', summary: 'Remove an emergency contact', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['HR Employees'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid')), new OA\Parameter(name: 'contactId', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Removed')])]
    public function destroyContact(string $id, string $contactId): JsonResponse
    {
        $this->employee($id)->emergencyContacts()->findOrFail($contactId)->delete();

        return $this->successResponse(null);
    }

    #[OA\Get(path: '/api/v1/hr/employees/{id}/residence-permits', operationId: 'listHrResidencePermits', summary: 'Residence and work permits of an employee', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['HR Employees'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'The permits')])]
    public function permits(string $id): JsonResponse
    {
        return $this->successResponse(ResidencePermitResource::collection($this->employee($id)->residencePermits));
    }

    #[OA\Post(path: '/api/v1/hr/employees/{id}/residence-permits', operationId: 'createHrResidencePermit', summary: 'Record a residence / work permit (permesso di soggiorno)', description: 'Not for EU/EEA/Swiss citizens: refused with 422 when the employee is flagged as such.', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['HR Employees'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 201, description: 'The permit'), new OA\Response(response: 422, description: 'Validation error')])]
    public function storePermit(SaveResidencePermitRequest $request, string $id): JsonResponse
    {
        $employee = $this->employee($id);

        if ($employee->is_eu_eea_ch_citizen === true) {
            return $this->problemDetailsResponse('Unprocessable Entity', __('hcm_master_data.permit.not_for_eu_citizen'), Response::HTTP_UNPROCESSABLE_ENTITY);
        }

        $permit = EmployeeResidencePermit::create([...$request->validated(), 'tenant_id' => $employee->tenant_id, 'employee_id' => $employee->id, 'created_by' => $request->user()?->id]);

        return $this->successResponse(new ResidencePermitResource($permit), statusCode: Response::HTTP_CREATED);
    }

    #[OA\Put(path: '/api/v1/hr/employees/{id}/residence-permits/{permitId}', operationId: 'updateHrResidencePermit', summary: 'Change a permit or flag its renewal', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['HR Employees'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid')), new OA\Parameter(name: 'permitId', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'The permit')])]
    public function updatePermit(SaveResidencePermitRequest $request, string $id, string $permitId): JsonResponse
    {
        $permit = $this->employee($id)->residencePermits()->findOrFail($permitId);
        $permit->fill([...$request->validated(), 'updated_by' => $request->user()?->id])->save();

        return $this->successResponse(new ResidencePermitResource($permit));
    }

    #[OA\Delete(path: '/api/v1/hr/employees/{id}/residence-permits/{permitId}', operationId: 'deleteHrResidencePermit', summary: 'Remove a permit record', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['HR Employees'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid')), new OA\Parameter(name: 'permitId', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Removed')])]
    public function destroyPermit(string $id, string $permitId): JsonResponse
    {
        $this->employee($id)->residencePermits()->findOrFail($permitId)->delete();

        return $this->successResponse(null);
    }

    #[OA\Post(path: '/api/v1/hr/employees/{id}/suspend', operationId: 'suspendHrEmployee', summary: 'Suspend an employee', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['HR Employees'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'The employee'), new OA\Response(response: 422, description: 'Invalid transition')])]
    public function suspend(EmployeeStatusPeriodRequest $request, string $id): JsonResponse
    {
        return $this->resolved($this->lifecycle->suspendEmployee($this->employee($id), $this->date($request), $request->validated('ends_on'), (string) $request->validated('reason'), $this->actorId($request)));
    }

    #[OA\Post(path: '/api/v1/hr/employees/{id}/reinstate', operationId: 'reinstateHrEmployee', summary: 'Reinstate a suspended employee', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['HR Employees'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'The employee')])]
    public function reinstate(EmployeeStatusPeriodRequest $request, string $id): JsonResponse
    {
        return $this->resolved($this->lifecycle->reinstateEmployee($this->employee($id), $this->date($request), $request->validated('reason'), $this->actorId($request)));
    }

    #[OA\Post(path: '/api/v1/hr/employees/{id}/parental-leave/start', operationId: 'startHrParentalLeave', summary: 'Start the parental leave of an employee', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['HR Employees'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'The employee')])]
    public function startParentalLeave(EmployeeStatusPeriodRequest $request, string $id): JsonResponse
    {
        return $this->resolved($this->lifecycle->startParentalLeave($this->employee($id), $this->date($request), $request->validated('ends_on'), $request->validated('reason'), $this->actorId($request)));
    }

    #[OA\Post(path: '/api/v1/hr/employees/{id}/parental-leave/end', operationId: 'endHrParentalLeave', summary: 'End the parental leave of an employee', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['HR Employees'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'The employee')])]
    public function endParentalLeave(EmployeeStatusPeriodRequest $request, string $id): JsonResponse
    {
        return $this->resolved($this->lifecycle->endParentalLeave($this->employee($id), $this->date($request), $request->validated('reason'), $this->actorId($request)));
    }

    private function resolved(Employee $employee): JsonResponse
    {
        return $this->successResponse(new EmployeeResource($employee));
    }

    private function date(EmployeeStatusPeriodRequest $request): string
    {
        return (string) ($request->validated('effective_date') ?? CarbonImmutable::today()->toDateString());
    }

    private function actorId(Request $request): ?string
    {
        $id = $request->user()?->getAuthIdentifier();

        return $id === null ? null : (string) $id;
    }

    private function employee(string $id): Employee
    {
        return Employee::query()->where('tenant_id', $this->tenantContext->getTenantId())->findOrFail($id);
    }
}
