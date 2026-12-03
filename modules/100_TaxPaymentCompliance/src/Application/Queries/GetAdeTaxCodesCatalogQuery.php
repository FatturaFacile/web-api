<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Application\Queries;

/** Search / filter of the Agenzia delle Entrate codici tributo with their compilation rules. */
final readonly class GetAdeTaxCodesCatalogQuery
{
    public function __construct(
        public ?string $search = null,
        public ?string $section = null,
        public ?string $group = null,
    ) {}
}
