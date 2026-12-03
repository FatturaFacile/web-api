<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Domain\Enums;

enum CalendarProvider: string
{
    case MicrosoftGraphOutlook = 'microsoft_graph_outlook';
    case GoogleCalendar = 'google_calendar';

    /**
     * The platform whose identity (and OAuth tokens) the calendar of this provider is reached with.
     */
    public function platform(): PlatformType
    {
        return match ($this) {
            self::MicrosoftGraphOutlook => PlatformType::MicrosoftTeamsEntraGraph,
            self::GoogleCalendar => PlatformType::GoogleWorkspace,
        };
    }
}
