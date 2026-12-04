<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Notifications;

use Illuminate\Bus\Queueable;
use Illuminate\Notifications\Notification;

/**
 * In-app notice for the portal users of a supplier invited to quote on a request for quotation. The email invitation is
 * sent separately; this one is stored (translated in the recipient locale plus translation keys and parameters) so the
 * notification bell of the portal shows it even when the email is lost or the supplier has no contact address.
 */
final class RfqInvitationPortalNotification extends Notification
{
    use Queueable;

    public function __construct(
        public readonly string $rfqId,
        public readonly string $rfqNumber,
        public readonly string $rfqTitle,
        public readonly string $buyerCompanyName,
        public readonly string $submissionDeadlineIso,
    ) {}

    /**
     * @return list<string>
     */
    public function via(object $notifiable): array
    {
        return ['database'];
    }

    /**
     * @return array<string, mixed>
     */
    public function toArray(object $notifiable): array
    {
        $params = $this->params();

        return [
            'type' => 'rfq_invitation',
            'title' => __('rfq.notifications.invitation_title', $params),
            'body' => __('rfq.notifications.invitation_body', $params),
            'title_key' => 'RFQ.NOTIFICATION.INVITATION_TITLE',
            'message_key' => 'RFQ.NOTIFICATION.INVITATION_BODY',
            'params' => $params,
            'rfq_id' => $this->rfqId,
            'submission_deadline' => $this->submissionDeadlineIso,
        ];
    }

    /**
     * @return array<string, string>
     */
    private function params(): array
    {
        return ['number' => $this->rfqNumber, 'title' => $this->rfqTitle, 'buyer' => $this->buyerCompanyName, 'deadline' => $this->submissionDeadlineIso];
    }
}
