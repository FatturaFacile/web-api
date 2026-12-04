<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Console;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Console\Command;
use Modules\ReturnableTransportItems\Application\Services\StatementService;
use Modules\ReturnableTransportItems\Domain\Exceptions\RtiRuleViolation;
use Throwable;

/**
 * E-mails the custody statement (PDF and portal link) to every counterparty that holds returnable items. --overdue-only limits it to counterparties with items
 * beyond their free days; --tenant= limits it to one company.
 */
final class SendCustodyStatementsCommand extends Command
{
    protected $signature = 'rti:send-custody-statements {--overdue-only : Only counterparties with overdue items} {--tenant= : Only this company}';

    protected $description = 'Sends the custody statements of returnable transport items to the counterparties that hold them';

    public function handle(TenantContext $tenants, StatementService $statements): int
    {
        $sent = 0;
        $skipped = 0;

        Tenant::query()->when($this->option('tenant'), fn ($query, $id) => $query->whereKey($id))->each(function (Tenant $tenant) use ($tenants, $statements, &$sent, &$skipped): void {
            $tenants->runWithTenant($tenant, function () use ($statements, &$sent, &$skipped): void {
                foreach ($statements->holders((bool) $this->option('overdue-only')) as $holder) {
                    try {
                        $statements->send($holder['type'], $holder['id']);
                        $sent++;
                    } catch (RtiRuleViolation) {
                        $skipped++;
                    } catch (Throwable $exception) {
                        $skipped++;
                        $this->warn('Counterparty '.$holder['id'].': '.$exception->getMessage());
                    }
                }
            });
        });

        $this->info($sent.' statement(s) sent, '.$skipped.' skipped.');

        return self::SUCCESS;
    }
}
