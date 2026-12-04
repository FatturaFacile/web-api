<?php

declare(strict_types=1);

namespace Modules\Projects\Queries;

/**
 * What waits for the decision of a manager: project entries for a project manager, weekly periods and expense reports
 * for a line manager.
 */
final readonly class GetManagerApprovalInboxQuery
{
    public const string ScopeProjectManager = 'pm';

    public const string ScopeLineManager = 'line_manager';

    public const string ScopeAll = 'all';

    public function __construct(public string $userId, public string $scope = self::ScopeAll) {}
}
