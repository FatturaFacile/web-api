<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Application\Queries;

use Modules\InternationalTaxEngine\Application\Services\TaxEngineDictionary;
use Modules\InternationalTaxEngine\Domain\Services\EuCountries;

final readonly class GetTaxEngineDictionaryHandler
{
    public function __construct(private TaxEngineDictionary $dictionary) {}

    /**
     * @return array<string, mixed>
     */
    public function handle(GetTaxEngineDictionaryQuery $query): array
    {
        $locale = $this->dictionary->language($query->locale);

        return [
            'locale' => $locale,
            'texts' => $this->dictionary->texts($locale),
            'catalogs' => $this->dictionary->catalogs($locale),
            'eu_members' => EuCountries::MEMBERS,
        ];
    }
}
