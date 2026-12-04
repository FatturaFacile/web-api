<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Jobs;

use App\Models\Tenant;
use Modules\ArubaEInvoicing\Application\Services\ArubaFinancialCommunicationService;
use Modules\ArubaEInvoicing\Models\ArubaConfiguration;
use Modules\ArubaEInvoicing\Models\ArubaFinancialCommunication;

/**
 * Reads the outcome of a financial communication (LIPE / dati fatture) until Aruba has it.
 */
final class PollArubaComfinJob extends ArubaTenantJob
{
    private const int MaxPolls = 24;

    public function __construct(string $tenantId, public readonly string $communicationId, public readonly int $poll = 1)
    {
        parent::__construct($tenantId);
    }

    protected function run(Tenant $tenant, ArubaConfiguration $configuration): void
    {
        $communication = ArubaFinancialCommunication::query()->find($this->communicationId);

        if ($communication === null || $communication->status !== ArubaFinancialCommunicationService::Submitted) {
            return;
        }

        $communication = app(ArubaFinancialCommunicationService::class)->refresh($configuration, $communication);

        if ($communication->status === ArubaFinancialCommunicationService::Submitted && $this->poll < self::MaxPolls) {
            self::dispatch($this->tenantId, $this->communicationId, $this->poll + 1)->delay(now()->addMinutes(5));
        }
    }
}
