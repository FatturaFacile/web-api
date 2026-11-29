<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Console;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Console\Command;
use Modules\NutritionPractice\Application\Services\ReminderService;
use Throwable;

/**
 * Sends the follow-up reminders (WhatsApp and/or e-mail) of every company whose next recommended visit approaches. A company that fails does not stop the
 * others; a visit date is reminded once.
 */
final class SendFollowUpRemindersCommand extends Command
{
    protected $signature = 'nutrition:send-followup-reminders {--tenant= : Remind one company only}';

    protected $description = 'Send the follow-up visit reminders of the care packages whose next recommended visit approaches';

    public function handle(ReminderService $reminders, TenantContext $context): int
    {
        $tenants = Tenant::query()->when($this->option('tenant'), static fn ($query, string $id) => $query->whereKey($id))->get();
        $sent = 0;
        $failed = 0;

        foreach ($tenants as $tenant) {
            try {
                $sent += $context->runWithTenant($tenant, static fn (): int => $reminders->sendDue());
            } catch (Throwable $exception) {
                $failed++;
                report($exception);
                $this->error($tenant->id.': '.$exception->getMessage());
            }
        }

        $this->info($sent.' reminder(s) sent.');

        return $failed === 0 ? self::SUCCESS : self::FAILURE;
    }
}
