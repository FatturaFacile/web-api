<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Application\Handlers;

use Illuminate\Support\Collection;
use Modules\TaxPaymentCompliance\Application\Queries\GetAdeTaxCodesCatalogQuery;
use Modules\TaxPaymentCompliance\Models\TaxCode;

/** Handles GetAdeTaxCodesCatalogQuery. */
final readonly class GetAdeTaxCodesCatalogHandler
{
    public function __construct(

    ) {}

    /** @return Collection<int, TaxCode> */
    public function handle(GetAdeTaxCodesCatalogQuery $query): Collection
    {
        return TaxCode::query()->where('is_active', true)
            ->when($query->section !== null, static fn ($builder) => $builder->where('section', $query->section))
            ->when($query->group !== null, static fn ($builder) => $builder->where('tax_group', $query->group))
            ->when($query->search !== null && $query->search !== '', static fn ($builder) => $builder->where('code', 'like', '%'.$query->search.'%'))
            ->orderBy('section')->orderBy('code')->get();
    }
}
