<?php

declare(strict_types=1);

namespace Modules\HumanResources\Notifications;

use Illuminate\Bus\Queueable;
use Illuminate\Notifications\Notification;

/**
 * Tells HR and the line manager that the fixed-term contract, the probation or the residence permit of an employee ends
 * soon. Stored as a database notification of each user.
 */
final class HrDeadlineNotification extends Notification
{
    use Queueable;

    public function __construct(
        public readonly string $activity,
        public readonly string $subjectId,
        public readonly string $employeeId,
        public readonly string $employeeName,
        public readonly string $dueDate,
        public readonly int $daysLeft,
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
            'activity' => $this->activity,
            'subject_id' => $this->subjectId,
            'employee_id' => $this->employeeId,
            'employee_name' => $this->employeeName,
            'due_date' => $this->dueDate,
            'days_left' => $this->daysLeft,
        ];
    }
}
