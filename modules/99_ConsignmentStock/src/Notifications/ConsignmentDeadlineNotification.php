<?php

declare(strict_types=1);

namespace Modules\ConsignmentStock\Notifications;

use Illuminate\Bus\Queueable;
use Illuminate\Notifications\Notification;

/**
 * Tells logistics and finance that a consignment lot approaches (30 and 7 days before) or has reached the statutory deadline. Stored as a database notification:
 * the texts come from the translation keys of the payload (CONSIGNMENT.NOTIFY.*).
 */
final class ConsignmentDeadlineNotification extends Notification
{
    use Queueable;

    public const string StageDays30 = 'days_30';

    public const string StageDays7 = 'days_7';

    public const string StageExpired = 'expired';

    public function __construct(
        public readonly string $stage,
        public readonly string $lotId,
        public readonly string $agreementId,
        public readonly string $agreementNumber,
        public readonly string $partnerName,
        public readonly string $productName,
        public readonly ?string $ddtNumber,
        public readonly string $deadlineDate,
        public readonly int $daysRemaining,
        public readonly float $openQuantity,
        public readonly bool $autoInvoiced,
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
        return [
            'title_key' => 'CONSIGNMENT.NOTIFY.TITLE_'.strtoupper($this->stage),
            'body_key' => 'CONSIGNMENT.NOTIFY.BODY_'.strtoupper($this->stage),
            'stage' => $this->stage,
            'lot_id' => $this->lotId,
            'agreement_id' => $this->agreementId,
            'agreement_number' => $this->agreementNumber,
            'partner_name' => $this->partnerName,
            'product_name' => $this->productName,
            'ddt_number' => $this->ddtNumber,
            'deadline_date' => $this->deadlineDate,
            'days_remaining' => $this->daysRemaining,
            'open_quantity' => $this->openQuantity,
            'auto_invoiced' => $this->autoInvoiced,
        ];
    }
}
