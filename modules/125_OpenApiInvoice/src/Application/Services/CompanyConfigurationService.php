<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Application\Services;

use Illuminate\Support\Arr;
use Modules\OpenApiInvoice\Application\Dto\ConfigurationRecord;
use Modules\OpenApiInvoice\Domain\Enums\OpenApiCountry;
use Modules\OpenApiInvoice\Domain\Exceptions\OpenApiInvoiceException;
use Modules\OpenApiInvoice\Domain\Exceptions\OpenApiNotFoundException;
use Modules\OpenApiInvoice\Models\OaiCompanyConfiguration;

/**
 * Company configurations registered at OpenAPI.com (IT / FR / DE / BE): creation, update, deletion, synchronisation with the
 * remote list, callback registration, Italian stores / cash registers and the French Annuaire. The local row mirrors the
 * answer of the API; passwords and PINs of the receipt authentication are forwarded and never stored.
 */
final class CompanyConfigurationService
{
    private const array CREATE_FIELDS = [
        'IT' => ['fiscal_id', 'name', 'email', 'receipts', 'customer_invoice', 'supplier_invoice', 'e_receipts', 'legal_storage', 'merchant_address', 'stores', 'receipts_authentication', 'api_configurations'],
        'FR' => ['fiscal_id', 'vat_id', 'name', 'email', 'customer_invoice', 'supplier_invoice', 'address', 'api_configurations'],
        'DE' => ['fiscal_id', 'name', 'email', 'customer_invoice', 'supplier_invoice', 'address', 'api_configurations'],
        'BE' => ['fiscal_id', 'vat_id', 'name', 'email', 'customer_invoice', 'supplier_invoice', 'address', 'api_configurations'],
    ];

    private const array UPDATE_FIELDS = [
        'IT' => ['receipts', 'merchant_address', 'stores', 'receipts_authentication', 'customer_invoice', 'supplier_invoice', 'e_receipts', 'legal_storage', 'api_configurations'],
        'FR' => ['customer_invoice', 'supplier_invoice', 'address', 'api_configurations'],
        'DE' => ['customer_invoice', 'supplier_invoice', 'address', 'api_configurations'],
        'BE' => ['customer_invoice', 'supplier_invoice', 'address', 'api_configurations'],
    ];

    public function __construct(
        private readonly SettingsService $settings,
        private readonly CallbackBindingBuilder $callbacks,
    ) {}

    /**
     * Mirrors the remote list of one country (or of every enabled one): upserts what exists remotely, removes what no longer does.
     *
     * @return array{synced: int, removed: int}
     */
    public function sync(?OpenApiCountry $only = null): array
    {
        $gateway = $this->settings->gateway();
        $setting = $this->settings->currentOrCreate();
        $countries = $only !== null ? [$only] : array_values(array_filter(OpenApiCountry::cases(), fn (OpenApiCountry $country): bool => $country->hasConfigurations() && $setting->countryEnabled($country->value)));
        $synced = 0;
        $removed = 0;

        foreach ($countries as $country) {
            $seen = [];

            foreach ($gateway->listConfigurations($country)->records() as $row) {
                $record = ConfigurationRecord::fromApi($row, $country);

                if ($record->fiscalId === '') {
                    continue;
                }

                $this->store($record);
                $seen[] = $record->fiscalId;
                $synced++;
            }

            $removed += OaiCompanyConfiguration::query()->where('country', $country->value)->whereNotIn('fiscal_id', $seen)->get()->each->delete()->count();
        }

        return ['synced' => $synced, 'removed' => $removed];
    }

    /**
     * @param  array<string, mixed>  $input
     */
    public function create(OpenApiCountry $country, array $input, bool $bindCallbacks = true): OaiCompanyConfiguration
    {
        $gateway = $this->settings->gateway();
        $payload = Arr::only($input, self::CREATE_FIELDS[$country->value] ?? []);

        if ($bindCallbacks && empty($payload['api_configurations'])) {
            $payload['api_configurations'] = $this->callbacks->build($this->settings->currentOrCreate(), $country);
        }

        $response = $gateway->createConfiguration($country, $payload);
        $model = $this->store(ConfigurationRecord::fromApi($this->withIdentity($response->record(), $payload), $country));

        if (! empty($payload['api_configurations'])) {
            $model->forceFill(['webhooks_registered_at' => now(), 'api_configurations' => $this->callbacks->redact((array) $payload['api_configurations'])])->save();
        }

        return $model;
    }

    /**
     * @param  array<string, mixed>  $input
     */
    public function update(OaiCompanyConfiguration $configuration, array $input): OaiCompanyConfiguration
    {
        $country = OpenApiCountry::from($configuration->country);
        $payload = Arr::only($input, self::UPDATE_FIELDS[$country->value] ?? []);

        if ($payload === []) {
            return $configuration;
        }

        $response = $this->settings->gateway()->updateConfiguration($country, $configuration->fiscal_id, $payload);

        return $this->store(ConfigurationRecord::fromApi($this->withIdentity($response->record(), ['fiscal_id' => $configuration->fiscal_id, 'name' => $configuration->name, 'email' => $configuration->email]), $country), $configuration);
    }

    public function delete(OaiCompanyConfiguration $configuration): void
    {
        $this->settings->gateway()->deleteConfiguration(OpenApiCountry::from($configuration->country), $configuration->fiscal_id);
        $configuration->delete();
    }

    /**
     * Binds the callbacks of the country to the webhook of the company (PATCH api_configurations).
     *
     * @param  list<string>|null  $events
     */
    public function registerCallbacks(OaiCompanyConfiguration $configuration, ?array $events = null): OaiCompanyConfiguration
    {
        $country = OpenApiCountry::from($configuration->country);
        $bindings = $this->callbacks->build($this->settings->currentOrCreate(), $country, $events);

        if ($bindings === []) {
            throw new OpenApiInvoiceException('no_callback_events', 'The domain has no callback events.', 422);
        }

        $this->settings->gateway()->updateConfiguration($country, $configuration->fiscal_id, ['api_configurations' => $bindings]);
        $configuration->forceFill(['api_configurations' => $this->callbacks->redact($bindings), 'webhooks_registered_at' => now()])->save();

        return $configuration->refresh();
    }

    /**
     * Refreshes one configuration from the API (GET /{CC}-configurations/{fiscal_id}).
     */
    public function refresh(OaiCompanyConfiguration $configuration): OaiCompanyConfiguration
    {
        $country = OpenApiCountry::from($configuration->country);
        $response = $this->settings->gateway()->getConfiguration($country, $configuration->fiscal_id);

        return $this->store(ConfigurationRecord::fromApi($this->withIdentity($response->record(), ['fiscal_id' => $configuration->fiscal_id, 'name' => $configuration->name, 'email' => $configuration->email]), $country), $configuration);
    }

    /**
     * @param  list<array<string, mixed>>  $cashRegisters
     */
    public function updateStoreCashRegisters(OaiCompanyConfiguration $configuration, string $storeId, array $cashRegisters): OaiCompanyConfiguration
    {
        $this->assertItalian($configuration);
        $response = $this->settings->gateway()->updateStoreCashRegisters($configuration->fiscal_id, $storeId, ['cash_registers' => $cashRegisters]);

        return $this->store(ConfigurationRecord::fromApi($this->withIdentity($response->record(), ['fiscal_id' => $configuration->fiscal_id, 'name' => $configuration->name, 'email' => $configuration->email]), OpenApiCountry::Italy), $configuration);
    }

    public function updateCashRegisterLabel(OaiCompanyConfiguration $configuration, string $storeId, string $cashRegisterId, string $label): OaiCompanyConfiguration
    {
        $this->assertItalian($configuration);
        $response = $this->settings->gateway()->updateCashRegister($configuration->fiscal_id, $storeId, $cashRegisterId, ['label' => $label]);

        return $this->store(ConfigurationRecord::fromApi($this->withIdentity($response->record(), ['fiscal_id' => $configuration->fiscal_id, 'name' => $configuration->name, 'email' => $configuration->email]), OpenApiCountry::Italy), $configuration);
    }

    /**
     * Reads the Annuaire registration of a French company and keeps it on the configuration.
     *
     * @return array<string, mixed>
     */
    public function annuaire(OaiCompanyConfiguration $configuration): array
    {
        $this->assertFrench($configuration);
        $data = $this->settings->gateway()->getAnnuaire($configuration->fiscal_id)->record();
        $configuration->forceFill(['annuaire' => $data])->save();

        return $data;
    }

    /**
     * @param  array<string, mixed>  $payload
     * @return array<string, mixed>
     */
    public function updateAnnuaire(OaiCompanyConfiguration $configuration, array $payload): array
    {
        $this->assertFrench($configuration);
        $data = $this->settings->gateway()->updateAnnuaire($configuration->fiscal_id, $payload)->record();
        $configuration->forceFill(['annuaire' => $data !== [] ? $data : ($configuration->annuaire ?? [])])->save();

        return $configuration->annuaire ?? [];
    }

    public function deleteAnnuaire(OaiCompanyConfiguration $configuration): void
    {
        $this->assertFrench($configuration);
        $this->settings->gateway()->deleteAnnuaire($configuration->fiscal_id);
        $configuration->forceFill(['annuaire' => null])->save();
    }

    public function findByFiscalId(OpenApiCountry $country, string $fiscalId): ?OaiCompanyConfiguration
    {
        return OaiCompanyConfiguration::query()->where('country', $country->value)->where('fiscal_id', $fiscalId)->first();
    }

    /**
     * Applies the answer of a store operation (discard / activate) to the matching store of the Italian configuration.
     *
     * @param  array<string, mixed>  $store
     */
    public function applyStore(string $storeId, array $store): void
    {
        foreach (OaiCompanyConfiguration::query()->where('country', 'IT')->get() as $configuration) {
            $stores = (array) ($configuration->stores ?? []);
            $found = false;

            foreach ($stores as $index => $existing) {
                if (($existing['store_id'] ?? null) === $storeId) {
                    $stores[$index] = array_merge($existing, $store);
                    $found = true;
                }
            }

            if ($found) {
                $configuration->forceFill(['stores' => $stores])->save();
            }
        }
    }

    public function find(string $id): OaiCompanyConfiguration
    {
        return OaiCompanyConfiguration::query()->find($id) ?? throw new OpenApiNotFoundException('configuration_not_found');
    }

    private function store(ConfigurationRecord $record, ?OaiCompanyConfiguration $existing = null): OaiCompanyConfiguration
    {
        $model = $existing ?? OaiCompanyConfiguration::query()->where('country', $record->country->value)->where('fiscal_id', $record->fiscalId)->first() ?? new OaiCompanyConfiguration;
        $attributes = $record->toAttributes();

        // Callback secrets are redacted before they are stored; an answer without bindings keeps what is known.
        if ($record->apiConfigurations !== null) {
            $attributes['api_configurations'] = $this->callbacks->redact($record->apiConfigurations);
        } else {
            unset($attributes['api_configurations']);
        }

        foreach (['stores', 'annuaire', 'address', 'vat_id', 'receipts_tax_code', 'remote_id'] as $nullable) {
            if ($attributes[$nullable] === null) {
                unset($attributes[$nullable]);
            }
        }

        if ($record->flags === []) {
            unset($attributes['flags']);
        } else {
            $attributes['flags'] = array_merge((array) ($model->flags ?? []), $record->flags);
        }

        $model->fill($attributes + ['last_synced_at' => now()])->forceFill(['last_synced_at' => now()])->save();

        return $model->refresh();
    }

    /**
     * An answer that does not echo the identity of the company (a PATCH answer without name or e-mail) keeps the known one.
     *
     * @param  array<string, mixed>  $answer
     * @param  array<string, mixed>  $known
     * @return array<string, mixed>
     */
    private function withIdentity(array $answer, array $known): array
    {
        foreach (['fiscal_id', 'name', 'email'] as $key) {
            if (empty($answer[$key]) && ! empty($known[$key])) {
                $answer[$key] = $known[$key];
            }
        }

        return $answer;
    }

    private function assertItalian(OaiCompanyConfiguration $configuration): void
    {
        if ($configuration->country !== 'IT') {
            throw new OpenApiInvoiceException('italian_only', 'Stores and cash registers exist for Italian companies only.', 422);
        }
    }

    private function assertFrench(OaiCompanyConfiguration $configuration): void
    {
        if ($configuration->country !== 'FR') {
            throw new OpenApiInvoiceException('french_only', 'The Annuaire exists for French companies only.', 422);
        }
    }
}
