<?php

declare(strict_types=1);

namespace Modules\DockScheduling\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\DockScheduling\Application\Services\DockService;
use Modules\DockScheduling\Application\Services\DockSettingsService;
use Modules\DockScheduling\Application\Services\YardService;
use Modules\DockScheduling\Domain\Enums\AppointmentStatus;
use Modules\DockScheduling\Domain\Enums\DockDirection;
use Modules\DockScheduling\Domain\Enums\DockEquipment;
use Modules\DockScheduling\Domain\Enums\DockType;
use Modules\DockScheduling\Domain\Enums\DriverLanguage;
use Modules\DockScheduling\Domain\Enums\DwellMilestone;
use Modules\DockScheduling\Domain\Enums\LiabilityClassification;
use Modules\DockScheduling\Domain\Enums\ReferenceType;
use Modules\DockScheduling\Http\Controllers\Concerns\ResolvesDockContext;
use Modules\DockScheduling\Http\Requests\SaveSettingsRequest;
use Modules\DockScheduling\Models\DockAppointment;
use Modules\DockScheduling\Models\DockSchedulingSetting;
use OpenApi\Attributes as OA;

/**
 * Enumerations, warehouses and tenant settings of the dock scheduling module.
 */
final class LookupController extends Controller
{
    use ApiResponse;
    use ResolvesDockContext;

    public function __construct(private readonly DockSettingsService $settings, private readonly YardService $yard, private readonly DockService $docks) {}

    #[OA\Get(path: '/api/v1/dock-scheduling/lookups', operationId: 'dockSchedulingLookups', summary: 'Dock types, statuses, languages, warehouses and the grace period', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Dock Scheduling'], responses: [new OA\Response(response: 200, description: 'Lookups')])]
    public function index(): JsonResponse
    {
        Gate::authorize('viewAny', DockAppointment::class);

        return $this->successResponse([
            'dock_types' => DockType::values(),
            'equipment' => DockEquipment::values(),
            'directions' => DockDirection::values(),
            'statuses' => AppointmentStatus::values(),
            'reference_types' => ReferenceType::values(),
            'languages' => DriverLanguage::values(),
            'liabilities' => LiabilityClassification::values(),
            'milestones' => DwellMilestone::values(),
            'warehouses' => $this->docks->warehouses(),
            'grace_period_minutes' => $this->settings->gracePeriodMinutes(),
            'thresholds' => $this->yard->thresholds(),
        ]);
    }

    #[OA\Get(path: '/api/v1/dock-scheduling/settings', operationId: 'dockSchedulingSettingsShow', summary: 'Grace period, arrival tolerance and lifetime of the carrier link', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Dock Scheduling'], responses: [new OA\Response(response: 200, description: 'Settings')])]
    public function showSettings(): JsonResponse
    {
        Gate::authorize('viewAny', DockSchedulingSetting::class);

        return $this->successResponse($this->settings->current());
    }

    #[OA\Put(path: '/api/v1/dock-scheduling/settings', operationId: 'dockSchedulingSettingsUpdate', summary: 'Change the settings of the module', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Dock Scheduling'], responses: [new OA\Response(response: 200, description: 'Settings saved')])]
    public function updateSettings(SaveSettingsRequest $request): JsonResponse
    {
        return $this->successResponse($this->settings->update($request->validated(), $this->userId($request)), $this->message('SAVED'));
    }
}
