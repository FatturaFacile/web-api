<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Application\Calendar;

use Illuminate\Contracts\Container\Container;
use Modules\CollaborationWorkspace\Application\Contracts\CalendarProviderClient;
use Modules\CollaborationWorkspace\Application\Contracts\ErpCalendarEventSource;
use Modules\CollaborationWorkspace\Domain\Enums\CalendarProvider;
use Modules\CollaborationWorkspace\Domain\Enums\ErpEntityType;
use Modules\CollaborationWorkspace\Infrastructure\Calendar\GoogleCalendarClient;
use Modules\CollaborationWorkspace\Infrastructure\Calendar\OutlookCalendarClient;

/**
 * The calendar providers and the ERP event sources, resolved from the container so a deployment or a test can replace any of them.
 */
final class CalendarRegistry
{
    public function __construct(private readonly Container $container) {}

    public function client(CalendarProvider $provider): CalendarProviderClient
    {
        /** @var CalendarProviderClient */
        return $this->container->make(match ($provider) {
            CalendarProvider::MicrosoftGraphOutlook => OutlookCalendarClient::class,
            CalendarProvider::GoogleCalendar => GoogleCalendarClient::class,
        });
    }

    public function source(ErpEntityType $type): ErpCalendarEventSource
    {
        /** @var ErpCalendarEventSource */
        return $this->container->make(match ($type) {
            ErpEntityType::CrmMeeting => CrmMeetingSource::class,
            ErpEntityType::FieldServiceVisit => FieldServiceVisitSource::class,
            ErpEntityType::HrLeave => ApprovedLeaveSource::class,
            ErpEntityType::TaxDeadline => TaxDeadlineSource::class,
        });
    }
}
