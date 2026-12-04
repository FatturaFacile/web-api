<?php

declare(strict_types=1);

namespace Modules\ProjectPortfolio\Enums;

enum KanbanStatus: string
{
    case Todo = 'todo';
    case InProgress = 'in_progress';
    case Review = 'review';
    case Done = 'done';
}
