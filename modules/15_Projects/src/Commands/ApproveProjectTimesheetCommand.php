<?php

declare(strict_types=1);

namespace Modules\Projects\Commands;

/**
 * Approves hours at one of the two levels: the project manager approves entries (ids are entry ids), the line manager
 * approves weekly periods (ids are period ids). The approval of the last pending level makes the hours final.
 */
final readonly class ApproveProjectTimesheetCommand
{
    public const string ProjectManager = 'project_manager';

    public const string LineManager = 'line_manager';

    /**
     * @param  list<string>  $ids
     */
    public function __construct(public string $level, public array $ids, public string $approverId) {}
}
