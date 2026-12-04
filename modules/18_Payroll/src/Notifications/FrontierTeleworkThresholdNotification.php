<?php

declare(strict_types=1);

namespace Modules\Payroll\Notifications;

use Illuminate\Bus\Queueable;
use Illuminate\Notifications\Notification;

/**
 * Tells the employee and the HR managers that the teleworking days of a cross-border worker are close to, or beyond, the 25 %
 * threshold of the IT-CH agreement. Stored as a database notification; it carries codes, the UI translates them.
 */
final class FrontierTeleworkThresholdNotification extends Notification
{
    use Queueable;

    /**
     * @param  list<string>  $risks
     */
    public function __construct(
        public readonly string $employeeId,
        public readonly string $employeeName,
        public readonly int $year,
        public readonly string $level,
        public readonly float $ratioPercent,
        public readonly array $risks,
        public readonly ?string $message = null,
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
            'activity' => 'payroll_frontier_telework_'.$this->level,
            'employee_id' => $this->employeeId,
            'employee_name' => $this->employeeName,
            'year' => $this->year,
            'level' => $this->level,
            'ratio_percent' => $this->ratioPercent,
            'risks' => $this->risks,
            'message' => $this->message,
        ];
    }
}
