<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Application\Dto;

use Modules\CollaborationWorkspace\Domain\Privacy\CalendarEventContent;

/**
 * One ERP record as it is published to a calendar: its id and the already masked content.
 */
final readonly class ErpCalendarItem
{
    public function __construct(
        public string $entityId,
        public CalendarEventContent $content,
    ) {}
}
