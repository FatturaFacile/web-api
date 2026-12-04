<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Domain\Enums;

enum SyncDirection: string
{
    case BiDirectional = 'bi_directional';
    case ErpToCalendarOnly = 'erp_to_calendar_only';

    public function readsFromCalendar(): bool
    {
        return $this === self::BiDirectional;
    }
}
