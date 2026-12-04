<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Application\Handlers;

use Modules\TaxPaymentCompliance\Application\Queries\SimulateRavvedimentoOperosoQuery;
use Modules\TaxPaymentCompliance\Application\Services\RavvedimentoService;

/** Handles SimulateRavvedimentoOperosoQuery. */
final readonly class SimulateRavvedimentoOperosoHandler
{
    public function __construct(
        private RavvedimentoService $service,
    ) {}

    /** @return array<string, mixed> */
    public function handle(SimulateRavvedimentoOperosoQuery $query): array
    {
        return $this->service->simulate($query->input);
    }
}
