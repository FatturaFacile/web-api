<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Application\Handlers;

use Modules\TaxPaymentCompliance\Application\Queries\GetF24DelegationDetailQuery;
use Modules\TaxPaymentCompliance\Application\Services\F24DelegationService;
use Modules\TaxPaymentCompliance\Models\ItalianF24TaxDelegation;

/** Handles GetF24DelegationDetailQuery. */
final readonly class GetF24DelegationDetailHandler
{
    public function __construct(
        private F24DelegationService $service,
    ) {}

    /** @return array{f24: ItalianF24TaxDelegation, issues: list<array{path: string, code: string, params: array<string, string|int>}>} */
    public function handle(GetF24DelegationDetailQuery $query): array
    {
        $f24 = $this->service->find($query->id);

        return ['f24' => $f24, 'issues' => $this->service->issues($f24)];
    }
}
