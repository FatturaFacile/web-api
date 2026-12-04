<?php

declare(strict_types=1);

namespace Modules\Fleet\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Response;
use Modules\Fleet\Application\Commands\AssignVehicleToEmployeeCommand;
use Modules\Fleet\Application\Handlers\AssignVehicleToEmployeeHandler;
use Modules\Fleet\Http\Controllers\Concerns\InteractsWithFleet;
use Modules\Fleet\Http\Requests\AssignVehicleRequest;
use Modules\Fleet\Http\Resources\AssignmentResource;
use Modules\Fleet\Models\FleetVehicle;
use OpenApi\Attributes as OA;

/**
 * Assigns or reassigns a vehicle to an employee, keeping the history of drivers.
 */
final class VehicleAssignCommandController extends Controller
{
    use InteractsWithFleet;

    #[OA\Post(path: '/api/v1/fleet/vehicles/{id}/assign', operationId: 'assignFleetVehicle', description: 'Assign the vehicle to an employee (or external driver) from a date: the previous assignment ends on that date, the new one records the fiscal usage and the monthly contribution of the employee, and the vehicle takes them (the fringe benefit is prorated from the effective date).', summary: 'Assign a vehicle to an employee', security: [['bearerAuth' => [], 'tenantHeader' => []]], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(type: 'object')), tags: ['Fleet'], parameters: [new OA\Parameter(ref: '#/components/parameters/FleetId')], responses: [
        new OA\Response(response: 201, description: 'Assignment created', content: new OA\JsonContent(type: 'object')),
        new OA\Response(ref: '#/components/responses/FleetUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/FleetForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/FleetNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/FleetUnprocessable', response: 422),
    ])]
    public function assign(AssignVehicleRequest $request, AssignVehicleToEmployeeHandler $handler, string $id): JsonResponse
    {
        $vehicle = FleetVehicle::query()->findOrFail($id);
        $this->authorize('update', $vehicle);

        $assignment = $handler->handle(new AssignVehicleToEmployeeCommand(
            tenantId: $this->tenantId(),
            vehicleId: $vehicle->id,
            employeeId: $request->validated('employee_id'),
            driverLabel: $request->validated('driver_label'),
            effectiveDate: (string) $request->validated('effective_date'),
            usageClassification: (string) $request->validated('usage_classification'),
            monthlyWithholding: (string) $request->validated('employee_monthly_withholding_gross', '0'),
            odometerKm: $request->validated('odometer_km') !== null ? (int) $request->validated('odometer_km') : null,
            notes: $request->validated('notes'),
        ));

        return (new AssignmentResource($assignment->load(['vehicle', 'employee'])))->response()->setStatusCode(Response::HTTP_CREATED);
    }
}
