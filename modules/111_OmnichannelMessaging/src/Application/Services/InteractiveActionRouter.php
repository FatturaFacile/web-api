<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Application\Services;

use App\Models\Appointment;
use App\Models\SalesOrder;
use Illuminate\Database\Eloquent\ModelNotFoundException;
use Modules\OmnichannelMessaging\Application\Support\ResolvedEntity;
use Modules\OmnichannelMessaging\Domain\Enums\LinkedEntityType;
use Modules\OmnichannelMessaging\Domain\Enums\MessageCategory;
use Modules\OmnichannelMessaging\Domain\Enums\ThreadStatus;
use Modules\OmnichannelMessaging\Models\ConversationThread;
use Modules\OmnichannelMessaging\Models\OmnichannelMessagingAccount;

/**
 * What a tap on an interactive button does in the ERP: confirm or ask to reschedule the linked appointment, confirm the linked order, send the payment
 * link of the linked invoice. Every action leaves a system line in the thread, which is the audit trail the operators see.
 */
final class InteractiveActionRouter
{
    public const string ConfirmAppointment = 'CONFIRM_APPOINTMENT';

    public const string RescheduleAppointment = 'RESCHEDULE_APPOINTMENT';

    public const string ConfirmOrder = 'CONFIRM_ORDER';

    public const string PayNow = 'PAY_NOW_TWINT_STRIPE';

    public function __construct(
        private readonly LinkedEntityResolver $entities,
        private readonly PaymentLinkProvider $paymentLinks,
        private readonly OutboundMessageQueuer $queuer,
        private readonly ThreadService $threads,
    ) {}

    /**
     * @return string the key of the system line that was recorded (under omnichannel_messages.system)
     */
    public function route(string $buttonId, ConversationThread $thread, OmnichannelMessagingAccount $account): string
    {
        $key = match ($buttonId) {
            self::ConfirmAppointment => $this->confirmAppointment($thread),
            self::RescheduleAppointment => $this->rescheduleAppointment($thread),
            self::ConfirmOrder => $this->confirmOrder($thread),
            self::PayNow => $this->payNow($thread, $account),
            default => 'button_pressed',
        };

        $this->queuer->recordSystemMessage($thread, __('omnichannel_messages.system.'.$key, ['button' => $buttonId, 'entity' => $this->label($thread)]), ['button_id' => $buttonId, 'action' => $key]);

        return $key;
    }

    private function confirmAppointment(ConversationThread $thread): string
    {
        $appointment = $this->linked($thread, LinkedEntityType::Appointment)?->model;

        if (! $appointment instanceof Appointment) {
            return 'no_linked_entity';
        }

        if ($appointment->cancelled_at !== null) {
            return 'appointment_already_cancelled';
        }

        $appointment->forceFill(['confirmed_at' => $appointment->confirmed_at ?? now()])->save();

        return 'appointment_confirmed';
    }

    private function rescheduleAppointment(ConversationThread $thread): string
    {
        $appointment = $this->linked($thread, LinkedEntityType::Appointment)?->model;

        if (! $appointment instanceof Appointment) {
            return 'no_linked_entity';
        }

        $note = __('omnichannel_messages.system.reschedule_note', ['date' => now()->format('d.m.Y H:i')]);
        $appointment->forceFill(['customer_notes' => trim((string) $appointment->customer_notes."\n".$note)])->save();
        $this->threads->changeStatus($thread, ThreadStatus::Open);

        return 'appointment_reschedule_requested';
    }

    private function confirmOrder(ConversationThread $thread): string
    {
        $order = $this->linked($thread, LinkedEntityType::SalesOrder)?->model;

        if (! $order instanceof SalesOrder) {
            return 'no_linked_entity';
        }

        if ($order->status !== 'draft') {
            return 'order_already_processed';
        }

        $order->forceFill(['status' => 'confirmed'])->save();

        return 'order_confirmed';
    }

    private function payNow(ConversationThread $thread, OmnichannelMessagingAccount $account): string
    {
        $entity = $this->linked($thread, LinkedEntityType::Invoice);

        if ($entity === null) {
            return 'no_linked_entity';
        }

        $link = $this->paymentLinks->linkFor($entity);

        if ($link === null) {
            return 'payment_link_unavailable';
        }

        $this->queuer->queueFreeform($thread, $account, __('omnichannel_messages.payment_link_reply', ['number' => $entity->label, 'link' => $link]), MessageCategory::Utility, null);

        return 'payment_link_sent';
    }

    private function linked(ConversationThread $thread, LinkedEntityType $type): ?ResolvedEntity
    {
        if ($thread->linked_entity_type !== $type || $thread->linked_entity_id === null) {
            return null;
        }

        try {
            return $this->entities->resolve($type, $thread->linked_entity_id);
        } catch (ModelNotFoundException) {
            return null;
        }
    }

    private function label(ConversationThread $thread): string
    {
        if ($thread->linked_entity_type === null || $thread->linked_entity_id === null) {
            return '';
        }

        try {
            return $this->entities->resolve($thread->linked_entity_type, $thread->linked_entity_id)->label;
        } catch (ModelNotFoundException) {
            return '';
        }
    }
}
