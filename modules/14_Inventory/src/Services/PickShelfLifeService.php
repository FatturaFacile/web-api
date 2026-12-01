<?php

declare(strict_types=1);

namespace Modules\Inventory\Services;

use App\Models\SalesOrder;
use App\Models\User;
use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Gate;
use Illuminate\Support\Facades\Hash;
use Modules\Inventory\Enums\OverrideReasonCode;
use Modules\Inventory\Enums\PickingStrategy;
use Modules\Inventory\Enums\ShelfLifeEnforcementMode;
use Modules\Inventory\Enums\ShelfLifeReferenceDate;
use Modules\Inventory\Enums\ShelfLifeTrackingMode;
use Modules\Inventory\Exceptions\ShelfLifeViolation;
use Modules\Inventory\Models\AllocationOverrideLog;
use Modules\Inventory\Models\StockItem;
use Modules\Inventory\Models\StockLot;
use Modules\Inventory\Models\StockPickLine;
use Modules\Inventory\Models\StockPickList;
use Modules\Inventory\Models\StockReservation;
use Modules\Inventory\Support\Decimal;

/**
 * Validates a pick against the FEFO sequence and the customer's minimum residual shelf life, and confirms it when the
 * pick is in order or when a manager authorizes the exception. Every authorized exception is written, in the same
 * transaction as the pick, to the immutable `allocation_override_logs`.
 */
final class PickShelfLifeService
{
    public function __construct(
        private readonly ShelfLifeCalculatorService $calculator,
        private readonly ShelfLifeRuleResolver $rules,
        private readonly FefoFifoAllocationEngine $engine,
        private readonly StockAllocationPlanner $planner,
        private readonly PickConfirmationService $confirmations,
    ) {}

    /**
     * What is wrong with picking the line's lot, if anything.
     *
     * @return array{severity: ?string, violations: list<array<string, mixed>>, selected_lot: ?array<string, mixed>, recommended_lot: ?array<string, mixed>, requirement: array<string, mixed>, context: array<string, ?string>}
     */
    public function evaluate(StockPickLine $line, ?string $salesChannel = null, ?CarbonImmutable $shipmentDate = null): array
    {
        $list = StockPickList::query()->with('warehouse')->findOrFail($line->stock_pick_list_id);
        $item = $line->item()->firstOrFail();
        $lot = $line->lot_id === null ? null : StockLot::query()->find($line->lot_id);
        [$orderId, $customerId, $order] = $this->orderOf($list);

        $requirement = $this->rules->resolve($item, $customerId, $salesChannel);
        $reference = $this->referenceDate($requirement->referenceDateType, $order, $shipmentDate);

        $context = [
            'sales_order_id' => $orderId,
            'sales_order_line_id' => $line->stock_reservation_id === null ? null : StockReservation::query()->whereKey($line->stock_reservation_id)->value('reserved_for_id'),
            'customer_id' => $customerId,
            'sales_channel' => $salesChannel,
            'reference_date' => $reference->toDateString(),
        ];

        $result = ['severity' => null, 'violations' => [], 'selected_lot' => null, 'recommended_lot' => null, 'requirement' => $requirement->toArray(), 'context' => $context];

        if ($lot === null) {
            return $result;
        }

        $assessment = $this->calculator->assessLot($lot, $item, $reference);
        $result['selected_lot'] = $this->lotSummary($lot, $assessment->toArray());

        $compliance = $this->calculator->compliance($assessment, $requirement);

        if (! $compliance['compliant']) {
            $result['violations'][] = [
                'type' => 'shelf_life',
                'severity' => $requirement->enforcement->value,
                'failed_on' => $compliance['failed_on'],
                'remaining_days' => $assessment->remainingDays,
                'residual_percent' => $assessment->residualPercent,
                'required_days' => $requirement->minResidualDays,
                'required_percent' => $requirement->minResidualPercent,
            ];
        }

        if ($list->warehouse !== null && $this->planner->strategyFor($item, $list->warehouse) === PickingStrategy::Fefo) {
            $earlier = $this->earlierEligibleLot($item, $list, $lot, $customerId, $salesChannel, $reference);

            if ($earlier !== null) {
                $result['recommended_lot'] = $earlier;
                $mode = ShelfLifeTrackingMode::tryFrom((string) $item->shelf_life_tracking_mode);
                $result['violations'][] = [
                    'type' => 'fefo_sequence',
                    'severity' => $mode === ShelfLifeTrackingMode::FefoStrict ? ShelfLifeEnforcementMode::HardBlock->value : ShelfLifeEnforcementMode::WarnWithOverride->value,
                    'recommended_lot_id' => $earlier['lot_id'],
                    'recommended_expiry' => $earlier['governing_date'],
                    'selected_expiry' => $assessment->governingDate,
                ];
            }
        }

        if ($result['violations'] !== []) {
            $hard = array_filter($result['violations'], static fn (array $violation): bool => $violation['severity'] === ShelfLifeEnforcementMode::HardBlock->value);
            $result['severity'] = $hard !== [] ? ShelfLifeEnforcementMode::HardBlock->value : ShelfLifeEnforcementMode::WarnWithOverride->value;
        }

        return $result;
    }

    /**
     * Confirms a pick, after the shelf-life check. A violation needs an override.
     *
     * @param  array{reason_code?: ?string, justification_notes?: ?string, authorizer_id?: ?string, authorizer_password?: ?string}|null  $override
     *
     * @throws ShelfLifeViolation when the pick is out of rule and no authorized override came with it
     */
    public function confirm(StockPickLine $line, string $quantity, User $operator, ?string $destinationBinId = null, ?array $override = null, ?string $salesChannel = null, ?string $ipAddress = null): StockPickLine
    {
        return DB::transaction(function () use ($line, $quantity, $operator, $destinationBinId, $override, $salesChannel, $ipAddress): StockPickLine {
            $evaluation = Decimal::isPositive($quantity) ? $this->evaluate($line, $salesChannel) : null;

            if ($evaluation !== null && $evaluation['violations'] !== []) {
                $payload = [
                    'violations' => $evaluation['violations'],
                    'selected_lot' => $evaluation['selected_lot'],
                    'recommended_lot' => $evaluation['recommended_lot'],
                    'requirement' => $evaluation['requirement'],
                ];

                if ($override === null || empty($override['reason_code']) || trim((string) ($override['justification_notes'] ?? '')) === '') {
                    throw $evaluation['severity'] === ShelfLifeEnforcementMode::HardBlock->value
                        ? ShelfLifeViolation::blocked($payload)
                        : ShelfLifeViolation::confirmationRequired($payload);
                }

                $authorizer = $this->authorizer($operator, $override);
                $this->record($line, $evaluation, $override, $operator, $authorizer, $ipAddress);
            }

            return $this->confirmations->confirm($line, $quantity, (string) $operator->id, $destinationBinId);
        });
    }

    /**
     * The manager who stands behind an override: the operator when they are one, else the named supervisor after a
     * credential check.
     *
     * @param  array{authorizer_id?: ?string, authorizer_password?: ?string}  $override
     */
    private function authorizer(User $operator, array $override): User
    {
        $authorizerId = $override['authorizer_id'] ?? null;

        if ($authorizerId === null || (string) $authorizerId === (string) $operator->id) {
            if (Gate::forUser($operator)->allows('inventory.override-fefo')) {
                return $operator;
            }

            throw ShelfLifeViolation::notAuthorized();
        }

        $supervisor = User::query()->find($authorizerId);
        $password = (string) ($override['authorizer_password'] ?? '');

        if ($supervisor === null || $password === '' || ! Hash::check($password, (string) $supervisor->password) || ! Gate::forUser($supervisor)->allows('inventory.override-fefo')) {
            throw ShelfLifeViolation::notAuthorized();
        }

        return $supervisor;
    }

    /**
     * @param  array<string, mixed>  $evaluation
     * @param  array{reason_code?: ?string, justification_notes?: ?string}  $override
     */
    private function record(StockPickLine $line, array $evaluation, array $override, User $operator, User $authorizer, ?string $ipAddress): void
    {
        $reason = OverrideReasonCode::tryFrom((string) $override['reason_code']) ?? OverrideReasonCode::ManagerException;
        $selected = $evaluation['selected_lot'] ?? [];
        $requirement = $evaluation['requirement'];
        $item = $line->item()->first();

        foreach ($evaluation['violations'] as $violation) {
            AllocationOverrideLog::create([
                'tenant_id' => $line->tenant_id,
                'sales_order_id' => $evaluation['context']['sales_order_id'],
                'sales_order_line_id' => $evaluation['context']['sales_order_line_id'],
                'pick_list_id' => $line->stock_pick_list_id,
                'pick_line_id' => $line->id,
                'stock_item_id' => $line->stock_item_id,
                'product_id' => $item?->product_id,
                'selected_lot_id' => $line->lot_id,
                'recommended_fefo_lot_id' => $evaluation['recommended_lot']['lot_id'] ?? null,
                'violation_type' => $violation['type'],
                'enforcement_mode' => $violation['severity'],
                'override_reason_code' => $reason->value,
                'justification_notes' => trim((string) $override['justification_notes']),
                'calculated_residual_days' => $selected['remaining_days'] ?? null,
                'calculated_residual_percent' => $selected['residual_percent'] ?? null,
                'required_residual_days' => $requirement['min_residual_days'],
                'required_residual_percent' => $requirement['min_residual_percent'],
                'requested_by_user_id' => $operator->id,
                'authorized_by_user_id' => $authorizer->id,
                'authorized_at' => now(),
                'ip_address' => $ipAddress,
            ]);
        }
    }

    /**
     * The first lot, in FEFO order, that is eligible and expires before the lot picked; null when the pick is in order.
     *
     * @return array<string, mixed>|null
     */
    private function earlierEligibleLot(StockItem $item, StockPickList $list, StockLot $selected, ?string $customerId, ?string $salesChannel, CarbonImmutable $reference): ?array
    {
        $selectedDate = $this->calculator->governingDate($selected, $item);
        $rows = $this->engine->eligibleInOrder($item, $list->warehouse, $customerId, $salesChannel, $reference);

        foreach ($rows as $row) {
            $lot = $row['lot'];

            if ($lot === null || (string) $lot->id === (string) $selected->id) {
                continue;
            }

            $date = $this->calculator->governingDate($lot, $item);

            if ($date === null || ($selectedDate !== null && $date->gte($selectedDate))) {
                // Rows come in FEFO order: nothing later can be earlier.
                return null;
            }

            return $this->lotSummary($lot, $row['assessment']?->toArray() ?? []);
        }

        return null;
    }

    /**
     * @param  array<string, mixed>  $assessment
     * @return array<string, mixed>
     */
    private function lotSummary(StockLot $lot, array $assessment): array
    {
        return [
            'lot_id' => (string) $lot->id,
            'lot_number' => $lot->lot_number,
            'expiration_date' => $lot->expiration_date?->toDateString(),
            'best_before_date' => $lot->best_before_date?->toDateString(),
            'governing_date' => $assessment['governing_date'] ?? null,
            'remaining_days' => $assessment['remaining_days'] ?? null,
            'residual_percent' => $assessment['residual_percent'] ?? null,
            'traffic_light' => $assessment['traffic_light'] ?? null,
        ];
    }

    /**
     * @return array{0: ?string, 1: ?string, 2: ?SalesOrder}
     */
    private function orderOf(StockPickList $list): array
    {
        $type = (string) $list->origin_document_type;

        if ($list->origin_document_id === null || ! in_array($type, ['sales_order', SalesOrder::class, 'App\\Models\\SalesOrder'], true)) {
            return [null, null, null];
        }

        $order = SalesOrder::query()->find($list->origin_document_id);

        return [$order === null ? null : (string) $order->id, $order?->contact_id === null ? null : (string) $order->contact_id, $order];
    }

    private function referenceDate(ShelfLifeReferenceDate $type, ?SalesOrder $order, ?CarbonImmutable $shipmentDate): CarbonImmutable
    {
        $today = $shipmentDate ?? CarbonImmutable::today();

        return match ($type) {
            ShelfLifeReferenceDate::OrderDate => $order?->date !== null ? CarbonImmutable::parse($order->date) : $today,
            ShelfLifeReferenceDate::DeliveryDate => $order?->due_date !== null ? CarbonImmutable::parse($order->due_date) : $today,
            ShelfLifeReferenceDate::ShipmentDate => $today,
        };
    }
}
