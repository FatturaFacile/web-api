<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\ElectronicsRepair\Application\Handlers\ReminderHandler;
use Modules\ElectronicsRepair\Application\Queries\RepairQueries;
use Modules\ElectronicsRepair\Application\Services\ImeiLookupService;
use Modules\ElectronicsRepair\Domain\Enums\BuybackPurpose;
use Modules\ElectronicsRepair\Domain\Enums\DamageType;
use Modules\ElectronicsRepair\Domain\Enums\DealerOrderStatus;
use Modules\ElectronicsRepair\Domain\Enums\DealerServiceType;
use Modules\ElectronicsRepair\Domain\Enums\DeviceCondition;
use Modules\ElectronicsRepair\Domain\Enums\DeviceType;
use Modules\ElectronicsRepair\Domain\Enums\FmiStatus;
use Modules\ElectronicsRepair\Domain\Enums\NotifyChannel;
use Modules\ElectronicsRepair\Domain\Enums\PriceTier;
use Modules\ElectronicsRepair\Domain\Enums\QualityTier;
use Modules\ElectronicsRepair\Domain\Enums\RmaStatus;
use Modules\ElectronicsRepair\Domain\Enums\TicketStatus;
use Modules\ElectronicsRepair\Domain\ValueObjects\DiagnosticPoints;
use Modules\ElectronicsRepair\Http\Controllers\Concerns\InteractsWithRepair;
use Modules\ElectronicsRepair\Http\Requests\EmptyActionRequest;
use Modules\ElectronicsRepair\Http\Requests\LookupRequest;
use Modules\ElectronicsRepair\Http\Requests\SaveTacRequest;
use Modules\ElectronicsRepair\Http\Resources\TacResource;
use Modules\ElectronicsRepair\Http\Resources\UnclaimedResource;
use Modules\ElectronicsRepair\Models\RepairTicket;
use Modules\ElectronicsRepair\Models\TacModel;
use OpenApi\Attributes as OA;

/**
 * Control tower of the repair shop: figures, the reference lists of the screens, the IMEI / TAC lookup and the unclaimed devices.
 */
final class OverviewController extends Controller
{
    use ApiResponse;
    use InteractsWithRepair;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/erepair/dashboard/stats', operationId: 'erepairDashboardStats', summary: 'Tickets per status, express overdue, pending quotes, low stock, RMA, loaners, unclaimed devices', security: self::SECURITY, tags: ['Electronics repair'], responses: [new OA\Response(response: 200, description: 'Stats')])]
    public function stats(RepairQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', RepairTicket::class);

        return $this->successResponse($queries->stats(), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/erepair/reference', operationId: 'erepairReference', summary: 'Enumerations, the 20 checklist points, the reminder ladder and the express window', security: self::SECURITY, tags: ['Electronics repair'], responses: [new OA\Response(response: 200, description: 'Reference lists')])]
    public function reference(): JsonResponse
    {
        Gate::authorize('viewAny', RepairTicket::class);

        return $this->successResponse([
            'ticket_statuses' => TicketStatus::values(),
            'quality_tiers' => QualityTier::values(),
            'fmi_statuses' => FmiStatus::values(),
            'damage_types' => DamageType::values(),
            'device_types' => DeviceType::values(),
            'device_conditions' => DeviceCondition::values(),
            'channels' => NotifyChannel::values(),
            'rma_statuses' => RmaStatus::values(),
            'dealer_services' => DealerServiceType::values(),
            'dealer_order_statuses' => DealerOrderStatus::values(),
            'price_tiers' => PriceTier::values(),
            'buyback_purposes' => BuybackPurpose::values(),
            'checklist_points' => DiagnosticPoints::KEYS,
            'reminder_days' => array_map('intval', (array) config('erepair.unclaimed_reminder_days')),
            'express_minutes' => config('erepair.express_minutes'),
            'store_hours' => config('erepair.store_hours'),
            'transitions' => collect(TicketStatus::cases())->mapWithKeys(static fn (TicketStatus $status): array => [
                $status->value => array_map(static fn (TicketStatus $target): string => $target->value, $status->manualTargets()),
            ])->all(),
        ], $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/erepair/lookup', operationId: 'erepairLookup', summary: 'Luhn check of an IMEI, TAC brand / model and the part quality tiers with live stock and prices', security: self::SECURITY, tags: ['Electronics repair'], responses: [new OA\Response(response: 200, description: 'Lookup')])]
    public function lookup(LookupRequest $request, ImeiLookupService $lookup): JsonResponse
    {
        Gate::authorize('viewAny', RepairTicket::class);

        return $this->successResponse($lookup->lookup((string) $request->validated('imei')), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/erepair/tacs', operationId: 'erepairTacStore', summary: 'Add a TAC of the shop to the catalogue of models', security: self::SECURITY, tags: ['Electronics repair'], responses: [new OA\Response(response: 201, description: 'TAC')])]
    public function storeTac(SaveTacRequest $request): JsonResponse
    {
        Gate::authorize('create', TacModel::class);
        $tac = new TacModel;
        $tac->fill($request->safe()->only(['tac', 'brand', 'model', 'device_type']))->save();

        return $this->createdResponse(new TacResource($tac), $this->message('tac_saved'));
    }

    #[OA\Get(path: '/api/v1/erepair/unclaimed', operationId: 'erepairUnclaimed', summary: 'Devices waiting at the counter with the days they wait and the reminders sent', security: self::SECURITY, tags: ['Electronics repair'], responses: [new OA\Response(response: 200, description: 'Unclaimed devices')])]
    public function unclaimed(RepairQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', RepairTicket::class);

        return $this->successResponse(UnclaimedResource::collection($queries->unclaimed()), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/erepair/unclaimed/reminders/run', operationId: 'erepairUnclaimedRemindersRun', summary: 'Send the unclaimed device reminders that are due now', security: self::SECURITY, tags: ['Electronics repair'], responses: [new OA\Response(response: 200, description: 'Sent and failed counts')])]
    public function runReminders(EmptyActionRequest $request, ReminderHandler $handler): JsonResponse
    {
        Gate::authorize('create', RepairTicket::class);

        return $this->successResponse($handler->processDue(), $this->message('reminders_run'));
    }
}
