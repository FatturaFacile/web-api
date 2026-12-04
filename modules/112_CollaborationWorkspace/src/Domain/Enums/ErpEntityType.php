<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Domain\Enums;

/**
 * The ERP records that appear in a synchronised calendar.
 */
enum ErpEntityType: string
{
    case CrmMeeting = 'crm_meeting';
    case FieldServiceVisit = 'field_service_visit';
    case HrLeave = 'hr_leave';
    case TaxDeadline = 'tax_deadline';

    /**
     * The column of the calendar binding that switches the type on.
     */
    public function bindingFlag(): string
    {
        return match ($this) {
            self::CrmMeeting => 'sync_crm_meetings',
            self::FieldServiceVisit => 'sync_field_service_visits',
            self::HrLeave => 'sync_approved_leaves',
            self::TaxDeadline => 'sync_tax_deadlines',
        };
    }

    /**
     * Whether the event of this type carries personal data of a person and is shown masked.
     */
    public function isPersonalAbsence(): bool
    {
        return $this === self::HrLeave;
    }
}
