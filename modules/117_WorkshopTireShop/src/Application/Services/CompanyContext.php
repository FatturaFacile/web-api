<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Application\Services;

use App\Models\Contact;
use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Database\Seeders\TranslationSeeder;
use Modules\WorkshopTireShop\Domain\Enums\CountryCode;

/**
 * The company the request works for: its id, its country (Switzerland or Italy), its VAT rates and currency, the language of the documents and the
 * display name of a customer.
 */
final class CompanyContext
{
    /** @var array<string, string> country by company id (a process can serve several companies) */
    private array $countries = [];

    public function __construct(private readonly TenantContext $tenant)
    {
    }

    public function tenantId(): string
    {
        return (string) $this->tenant->getTenantId();
    }

    /**
     * CH or IT: the country of the company, the configured default when it has none or another one.
     */
    public function country(): string
    {
        $tenantId = $this->tenantId();

        if (isset($this->countries[$tenantId])) {
            return $this->countries[$tenantId];
        }

        $country = strtoupper((string) Tenant::query()->whereKey($tenantId)->value('country'));

        return $this->countries[$tenantId] = in_array($country, CountryCode::values(), true) ? $country : (string) config('workshop_tire_shop.default_country', 'CH');
    }

    /**
     * The country of a customer when it is CH or IT, otherwise the one of the company.
     */
    public function countryOf(?Contact $customer): string
    {
        $country = strtoupper((string) ($customer?->country ?? ''));

        return in_array($country, CountryCode::values(), true) ? $country : $this->country();
    }

    public function currency(string $country): string
    {
        return (string) config('workshop_tire_shop.currency.'.$country, 'CHF');
    }

    /**
     * Percent rate with two decimals ("8.10").
     */
    public function vatRate(string $country, string $regime = 'standard'): string
    {
        return number_format((float) config('workshop_tire_shop.vat.'.$country.'.'.$regime, 0.0), 2, '.', '');
    }

    /**
     * Supported language of a locale tag ("de-CH" becomes "de"); English when unknown.
     */
    public function language(?string $locale = null): string
    {
        $language = strtolower(substr((string) ($locale ?? app()->getLocale()), 0, 2));

        return in_array($language, TranslationSeeder::LOCALES, true) ? $language : 'en';
    }

    public function customerName(?Contact $customer): string
    {
        if ($customer === null) {
            return '';
        }

        $company = trim((string) $customer->company_name);

        return $company !== '' ? $company : trim($customer->first_name.' '.$customer->last_name);
    }
}
