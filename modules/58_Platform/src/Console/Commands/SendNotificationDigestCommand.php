<?php

declare(strict_types=1);

namespace Modules\Platform\Console\Commands;

use Illuminate\Console\Command;
use Modules\Platform\Services\NotificationDigestService;

/**
 * Aggregates queued notification digest items and sends summary notifications.
 */
final class SendNotificationDigestCommand extends Command
{
    protected $signature = 'platform:notifications-digest {--frequency=daily_digest : Digest frequency (daily_digest or weekly_digest)}';

    protected $description = 'Dispatch queued notification digest summaries to users.';

    public function handle(NotificationDigestService $digestService): int
    {
        $count = $digestService->flush();
        $this->info("Dispatched {$count} notification digest(s) ({$this->option('frequency')}).");

        return self::SUCCESS;
    }
}
