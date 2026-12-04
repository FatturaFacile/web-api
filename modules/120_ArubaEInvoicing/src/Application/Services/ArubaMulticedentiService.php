<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Application\Services;

use Carbon\CarbonImmutable;
use Modules\ArubaEInvoicing\Domain\Exceptions\ArubaApiException;
use Modules\ArubaEInvoicing\Infrastructure\ArubaClient;
use Modules\ArubaEInvoicing\Models\ArubaConfiguration;
use Modules\ArubaEInvoicing\Models\ArubaMulticedente;
use Throwable;

/**
 * Companies linked to the Aruba account (multicedenti, for intermediaries and groups): synchronisation of the list, one company, and the usage report
 * that Aruba prepares in the background.
 */
final class ArubaMulticedentiService
{
    private const int PageSize = 100;

    public function __construct(private readonly ArubaClient $client) {}

    /**
     * @return int number of companies read
     *
     * @throws ArubaApiException
     */
    public function sync(ArubaConfiguration $configuration): int
    {
        $count = 0;
        $page = 1;

        do {
            $answer = $this->client->multicedenti($configuration, ['size' => self::PageSize, 'page' => $page]);

            foreach ((array) ($answer['content'] ?? []) as $item) {
                $this->store((array) $item);
                $count++;
            }

            $last = (bool) ($answer['last'] ?? true);
            $page++;
        } while (! $last);

        $configuration->forceFill(['last_multicedenti_sync_at' => now()])->save();

        return $count;
    }

    /**
     * @throws ArubaApiException
     */
    public function refresh(ArubaConfiguration $configuration, ArubaMulticedente $company): ArubaMulticedente
    {
        return $this->store($this->client->multicedenteById($configuration, $company->aruba_id));
    }

    /**
     * Ask for the usage report and attach it to the companies. Aruba answers "not ready" the first time: ask again after the returned delay.
     *
     * @return array{ready: bool, retry_after: int, updated: int}
     *
     * @throws ArubaApiException
     */
    public function report(ArubaConfiguration $configuration): array
    {
        $answer = $this->client->multicedentiReport($configuration);

        if (! $answer['ready']) {
            return ['ready' => false, 'retry_after' => $answer['retry_after'], 'updated' => 0];
        }

        $updated = 0;

        foreach ($answer['report'] as $report) {
            foreach ((array) ($report['list'] ?? []) as $entry) {
                $entry = (array) $entry;
                $company = isset($entry['id']) ? ArubaMulticedente::query()->where('aruba_id', (string) $entry['id'])->first() : null;

                if ($company !== null) {
                    $company->forceFill(['report' => [...$entry, 'processingDate' => $report['processingDate'] ?? null]])->save();
                    $updated++;
                }
            }
        }

        return ['ready' => true, 'retry_after' => 0, 'updated' => $updated];
    }

    /**
     * @param  array<string, mixed>  $item
     */
    private function store(array $item): ArubaMulticedente
    {
        $company = ArubaMulticedente::query()->firstOrNew(['aruba_id' => (string) ($item['id'] ?? '')]);

        $company->fill([
            'country_code' => $item['countryCode'] ?? $company->country_code,
            'vat_code' => $item['vatCode'] ?? $company->vat_code,
            'description' => $item['description'] ?? $company->description,
            'status' => $item['status'] ?? $company->status,
            'used_space_kb' => isset($item['usedSpaceKB']) ? (int) $item['usedSpaceKB'] : $company->used_space_kb,
            'aruba_created_at' => $this->date($item['creationDate'] ?? null) ?? $company->aruba_created_at,
            'synced_at' => now(),
        ])->save();

        return $company;
    }

    private function date(mixed $value): ?CarbonImmutable
    {
        try {
            return $value === null || $value === '' ? null : CarbonImmutable::parse((string) $value);
        } catch (Throwable) {
            return null;
        }
    }
}
