<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Jobs;

use App\Models\Tenant;
use Modules\ArubaEInvoicing\Application\Services\ArubaEsitoCommittenteService;
use Modules\ArubaEInvoicing\Models\ArubaConfiguration;
use Modules\ArubaEInvoicing\Models\ArubaEsitoCommittente;

/**
 * Follows the processing of a buyer outcome until Aruba and the SDI have finished with it.
 */
final class PollArubaEsitoJob extends ArubaTenantJob
{
    private const int MaxPolls = 20;

    public function __construct(string $tenantId, public readonly string $esitoId, public readonly int $poll = 1)
    {
        parent::__construct($tenantId);
    }

    protected function run(Tenant $tenant, ArubaConfiguration $configuration): void
    {
        $esito = ArubaEsitoCommittente::query()->find($this->esitoId);

        if ($esito === null || $esito->status !== ArubaEsitoCommittente::StatusProcessing) {
            return;
        }

        $esito = app(ArubaEsitoCommittenteService::class)->refresh($configuration, $esito);

        if ($esito->status === ArubaEsitoCommittente::StatusProcessing && $this->poll < self::MaxPolls) {
            self::dispatch($this->tenantId, $this->esitoId, $this->poll + 1)->delay(now()->addSeconds(30 * $this->poll));
        }
    }
}
