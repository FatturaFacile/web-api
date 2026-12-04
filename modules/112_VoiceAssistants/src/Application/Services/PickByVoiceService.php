<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Application\Services;

use App\Exceptions\BusinessRuleException;
use App\Models\User;
use Illuminate\Support\Collection;
use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Str;
use Illuminate\Validation\ValidationException;
use Modules\Manufacturing\Contracts\ProductionExecutionServiceInterface;
use Modules\Manufacturing\DTOs\ConfirmOperationDTO;
use Modules\Manufacturing\Exceptions\ManufacturingOperationException;
use Modules\Manufacturing\Models\MfgProductionOrder;
use Modules\Manufacturing\Models\MfgProductionOrderOperation;
use Modules\VoiceAssistants\Application\Support\IntentResult;
use Modules\VoiceAssistants\Application\Support\SpokenValue;
use Modules\VoiceAssistants\Application\Support\VoiceExecutionContext;
use Modules\VoiceAssistants\Domain\Support\PickCheckDigit;
use Modules\VoiceAssistants\Domain\Support\SpokenNumber;
use Modules\Wms\Models\PickingTask;
use Modules\Wms\Models\PickingTaskLine;
use Modules\Wms\Picking\Enums\ShortReason;
use Modules\Wms\Picking\Services\PickExecutionService;

/**
 * The hands-free picking loop. The operator asks for the next task, the system reads out the location, the quantity and the item; the operator answers
 * with the check digits of the location (and, if they want, the last characters of the item barcode) and the picked quantity; the system confirms the
 * pick through the real warehouse service (Mod 056) and reads the next one. The same loop confirms the next shop-floor operation of an open production
 * order (Mod 064). The check digits are the proof of presence, so a user who has not verified the Voice PIN cannot confirm without them.
 */
final class PickByVoiceService
{
    public const string MODE_WAREHOUSE = 'warehouse';

    public const string MODE_PRODUCTION = 'production';

    private const array PICKABLE_WAVES = ['released', 'in_progress', 'partially_picked'];

    public function __construct(
        private readonly PickExecutionService $picking,
        private readonly ProductionExecutionServiceInterface $production,
    ) {}

    /**
     * Reads out the next task of the operator.
     */
    public function next(VoiceExecutionContext $context): IntentResult
    {
        $executed = PickExecutionService::class.'::start';
        $mode = $this->requestedMode($context);

        if ($mode !== self::MODE_PRODUCTION) {
            $line = $this->nextLine($context->user);

            if ($line !== null) {
                $this->rememberMode($context, self::MODE_WAREHOUSE);

                return $this->instruct($line, $executed, 'pick.next');
            }
        }

        if ($mode !== self::MODE_WAREHOUSE) {
            $operation = $this->nextOperation();

            if ($operation !== null) {
                $this->rememberMode($context, self::MODE_PRODUCTION);

                return $this->instructOperation($operation, $executed, 'pick.mes_next');
            }
        }

        return IntentResult::say('pick.none', $executed, [], ['task' => null]);
    }

    /**
     * Confirms the current task with what the operator said.
     */
    public function confirm(VoiceExecutionContext $context): IntentResult
    {
        $mode = $this->requestedMode($context) ?? $this->rememberedMode($context);

        if ($mode === self::MODE_PRODUCTION) {
            return $this->confirmOperation($context);
        }

        if ($mode === null && $this->nextLine($context->user) === null && $this->nextOperation() !== null) {
            return $this->confirmOperation($context);
        }

        return $this->confirmLine($context);
    }

    private function confirmLine(VoiceExecutionContext $context): IntentResult
    {
        $executed = PickExecutionService::class.'::confirm';
        $line = $this->nextLine($context->user);

        if ($line === null) {
            return IntentResult::say('pick.none', $executed, [], ['task' => null]);
        }

        $expectedDigits = $this->locationDigits($line);
        $check = $this->checkProof($context, $expectedDigits, $executed, $line);

        if ($check instanceof IntentResult) {
            return $check;
        }

        $suffix = $context->slotString('item_suffix');
        $expectedSuffix = $this->itemSuffix($line);

        if ($suffix !== null && $expectedSuffix !== '' && ! PickCheckDigit::matches($suffix, $expectedSuffix)) {
            return IntentResult::fail('pick.item_suffix_wrong', 'item_suffix_wrong', $executed, ['suffix' => SpokenValue::digits($expectedSuffix)], true);
        }

        $requested = (float) $line->quantity_requested;
        $spoken = SpokenNumber::decimal($context->slot('quantity'));
        $quantity = $spoken ?? $requested;

        if ($quantity < 0) {
            return IntentResult::fail('pick.quantity_invalid', 'quantity_invalid', $executed, [], true);
        }

        if ($quantity > $requested) {
            return IntentResult::fail('pick.quantity_over', 'quantity_over', $executed, ['requested' => SpokenValue::number($requested)], true);
        }

        $userId = (string) $context->user->id;

        try {
            if ($quantity < $requested) {
                $reason = ShortReason::tryFrom((string) $context->slotString('short_reason')) ?? ShortReason::Other;
                $this->picking->short($line, SpokenNumber::quantity($quantity), $reason->value, $userId);
                $executed = PickExecutionService::class.'::short';
            } else {
                $this->picking->confirm($line, $userId, SpokenNumber::quantity($quantity));
            }
        } catch (BusinessRuleException|ValidationException $exception) {
            return IntentResult::fail('pick.rejected', 'pick_rejected', $executed, ['reason' => $this->reason($exception)]);
        }

        $data = ['line_id' => (string) $line->id, 'confirmed_quantity' => SpokenNumber::quantity($quantity), 'short' => $quantity < $requested];
        $following = $this->nextLine($context->user);
        $speech = [[$quantity < $requested ? 'pick.short_recorded' : 'pick.confirmed', ['quantity' => SpokenValue::number($quantity)]]];

        if ($following === null) {
            $speech[] = ['pick.all_done', []];

            return new IntentResult($speech, $executed, $data + ['next' => null]);
        }

        $next = $this->instruct($following, $executed, 'pick.next');

        return new IntentResult([...$speech, ...$next->speech], $executed, $data + ['next' => $next->data], true, null, true, 'pick.reprompt');
    }

    private function confirmOperation(VoiceExecutionContext $context): IntentResult
    {
        $executed = ProductionExecutionServiceInterface::class.'::confirmOperation';
        $operation = $this->nextOperation();

        if ($operation === null) {
            return IntentResult::say('pick.none', $executed, [], ['task' => null]);
        }

        /** @var MfgProductionOrder $order */
        $order = $operation->productionOrder;
        $length = (int) config('voice_assistant.pick_by_voice.check_digit_length', 2);
        $expected = PickCheckDigit::forLocation(null, (string) $order->order_number, $length);
        $check = $this->checkProof($context, $expected, $executed, null);

        if ($check instanceof IntentResult) {
            return $check;
        }

        $remaining = max(0.0, (float) $order->target_quantity - (float) $operation->completed_quantity);
        $good = SpokenNumber::decimal($context->slot('quantity')) ?? $remaining;
        $scrap = SpokenNumber::decimal($context->slot('scrap')) ?? 0.0;

        if ($good < 0 || $scrap < 0 || ($good + $scrap) <= 0) {
            return IntentResult::fail('pick.quantity_invalid', 'quantity_invalid', $executed, [], true);
        }

        try {
            $this->production->confirmOperation($order, $operation, new ConfirmOperationDTO(
                goodQuantity: SpokenNumber::quantity($good),
                scrapQuantity: SpokenNumber::quantity($scrap),
                scrapReason: $scrap > 0 ? 'voice_declared' : null,
                isFinal: $good >= $remaining,
                postingUuid: (string) Str::uuid(),
            ), (string) $context->user->id);
        } catch (ManufacturingOperationException|BusinessRuleException|ValidationException $exception) {
            return IntentResult::fail('pick.rejected', 'operation_rejected', $executed, ['reason' => $this->reason($exception)]);
        }

        $data = ['operation_id' => (string) $operation->id, 'order_number' => (string) $order->order_number, 'good_quantity' => SpokenNumber::quantity($good)];
        $speech = [['pick.mes_confirmed', ['quantity' => SpokenValue::number($good), 'operation' => (string) ($operation->name ?: $operation->operation_code)]]];
        $following = $this->nextOperation();

        if ($following === null) {
            $speech[] = ['pick.all_done', []];

            return new IntentResult($speech, $executed, $data + ['next' => null]);
        }

        $next = $this->instructOperation($following, $executed, 'pick.mes_next');

        return new IntentResult([...$speech, ...$next->speech], $executed, $data + ['next' => $next->data], true, null, true, 'pick.reprompt');
    }

    /**
     * The proof of presence: an open PIN window, or the right check digits. Returns the spoken refusal, or null when the operator is cleared.
     *
     * @param  PickingTaskLine|null  $line  the line that is being confirmed (to read the location again), null for a production operation
     */
    private function checkProof(VoiceExecutionContext $context, string $expectedDigits, string $executed, ?PickingTaskLine $line): ?IntentResult
    {
        $said = $context->slotString('check_digit');

        if ($said === null) {
            if ($context->pinVerified) {
                return null;
            }

            return IntentResult::fail('pick.check_digit_required', 'check_digit_required', $executed, [
                'location' => $line === null ? '' : SpokenValue::digits($this->locationCode($line)),
            ], true, 'pick.check_digit_required');
        }

        if (! PickCheckDigit::matches($said, $expectedDigits)) {
            return IntentResult::fail('pick.check_digit_wrong', 'check_digit_wrong', $executed, [], true, 'pick.check_digit_required');
        }

        return null;
    }

    private function nextLine(User $user): ?PickingTaskLine
    {
        $tasks = PickingTask::query()
            ->whereIn('status', [PickingTask::Pending, PickingTask::InProgress])
            ->where(static function ($query) use ($user): void {
                $query->where('assigned_user_id', $user->id)->orWhereNull('assigned_user_id');
            })
            ->whereHas('wave', static fn ($query) => $query->whereIn('status', self::PICKABLE_WAVES))
            ->orderByRaw('CASE WHEN assigned_user_id IS NULL THEN 1 ELSE 0 END')
            ->orderBy('handoff_sequence')
            ->orderBy('created_at')
            ->limit(10)
            ->get();

        foreach ($tasks as $task) {
            $line = PickingTaskLine::query()
                ->with(['sourceLocation', 'stockItem'])
                ->where('picking_task_id', $task->id)
                ->where('status', 'pending')
                ->orderBy('route_sequence')
                ->first();

            if ($line === null) {
                continue;
            }

            try {
                $this->picking->start($task, (string) $user->id);
            } catch (BusinessRuleException) {
                continue;
            }

            return $line;
        }

        return null;
    }

    private function nextOperation(): ?MfgProductionOrderOperation
    {
        /** @var Collection<int, MfgProductionOrderOperation> $candidates */
        $candidates = MfgProductionOrderOperation::query()
            ->with('productionOrder')
            ->whereIn('status', ['pending', 'in_progress'])
            ->where('is_subcontracted', false)
            ->whereHas('productionOrder', static fn ($query) => $query->whereIn('status', MfgProductionOrder::OpenStatuses))
            ->orderBy('sequence')
            ->limit(60)
            ->get();

        return $candidates
            ->sortBy(static fn (MfgProductionOrderOperation $operation): string => ($operation->productionOrder?->planned_start_date?->format('Y-m-d') ?? '9999-12-31').'|'.$operation->production_order_id.'|'.str_pad((string) $operation->sequence, 6, '0', STR_PAD_LEFT))
            ->first(static function (MfgProductionOrderOperation $operation): bool {
                return ! MfgProductionOrderOperation::query()
                    ->where('production_order_id', $operation->production_order_id)
                    ->where('sequence', '<', $operation->sequence)
                    ->where('status', '!=', 'completed')
                    ->exists();
            });
    }

    private function instruct(PickingTaskLine $line, string $executed, string $key): IntentResult
    {
        $location = $this->locationCode($line);
        $suffix = $this->itemSuffix($line);

        return new IntentResult([[$key, [
            'location' => SpokenValue::digits($location),
            'quantity' => SpokenValue::number((float) $line->quantity_requested),
            'item' => (string) ($line->stockItem->name ?? ''),
            'uom' => (string) ($line->stockItem->uom ?? ''),
        ]]], $executed, [
            'mode' => self::MODE_WAREHOUSE,
            'line_id' => (string) $line->id,
            'location' => $location,
            'check_digit' => $this->locationDigits($line),
            'quantity' => (string) $line->quantity_requested,
            'item' => (string) ($line->stockItem->name ?? ''),
            'item_suffix' => $suffix,
        ], true, null, true, 'pick.reprompt');
    }

    private function instructOperation(MfgProductionOrderOperation $operation, string $executed, string $key): IntentResult
    {
        /** @var MfgProductionOrder $order */
        $order = $operation->productionOrder;
        $remaining = max(0.0, (float) $order->target_quantity - (float) $operation->completed_quantity);
        $length = (int) config('voice_assistant.pick_by_voice.check_digit_length', 2);

        return new IntentResult([[$key, [
            'order' => SpokenValue::digits((string) $order->order_number),
            'operation' => (string) ($operation->name ?: $operation->operation_code),
            'quantity' => SpokenValue::number($remaining),
        ]]], $executed, [
            'mode' => self::MODE_PRODUCTION,
            'operation_id' => (string) $operation->id,
            'order_number' => (string) $order->order_number,
            'operation' => (string) ($operation->name ?: $operation->operation_code),
            'check_digit' => PickCheckDigit::forLocation(null, (string) $order->order_number, $length),
            'quantity' => SpokenNumber::quantity($remaining),
        ], true, null, true, 'pick.reprompt');
    }

    private function locationCode(PickingTaskLine $line): string
    {
        return (string) ($line->sourceLocation->code ?? '');
    }

    private function locationDigits(PickingTaskLine $line): string
    {
        return PickCheckDigit::forLocation($line->sourceLocation?->barcode, $line->sourceLocation->code, (int) config('voice_assistant.pick_by_voice.check_digit_length', 2));
    }

    private function itemSuffix(PickingTaskLine $line): string
    {
        $item = $line->stockItem;

        return $item === null ? '' : PickCheckDigit::itemSuffix($item->barcode_ean13 ?: $item->barcode_custom, $item->sku, (int) config('voice_assistant.pick_by_voice.barcode_suffix_length', 4));
    }

    private function requestedMode(VoiceExecutionContext $context): ?string
    {
        return match (mb_strtolower((string) $context->slotString('mode'))) {
            'warehouse', 'picking', 'pick' => self::MODE_WAREHOUSE,
            'production', 'shop_floor', 'mes' => self::MODE_PRODUCTION,
            default => null,
        };
    }

    private function rememberMode(VoiceExecutionContext $context, string $mode): void
    {
        Cache::put($this->modeKey($context), $mode, now()->addSeconds((int) config('voice_assistant.session.ttl_seconds', 900)));
    }

    private function rememberedMode(VoiceExecutionContext $context): ?string
    {
        $mode = Cache::get($this->modeKey($context));

        return is_string($mode) ? $mode : null;
    }

    private function modeKey(VoiceExecutionContext $context): string
    {
        return 'voice:pickmode:'.$context->linking->id.':'.hash('sha256', $context->sessionId);
    }

    private function reason(\Throwable $exception): string
    {
        if ($exception instanceof ValidationException) {
            return (string) collect($exception->errors())->flatten()->first();
        }

        return $exception->getMessage();
    }
}
