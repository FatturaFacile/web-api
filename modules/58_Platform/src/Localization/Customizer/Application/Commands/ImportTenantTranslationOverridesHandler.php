<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Customizer\Application\Commands;

use Illuminate\Support\Facades\DB;
use Modules\Platform\Localization\Customizer\Application\Data\OverrideVerdict;
use Modules\Platform\Localization\Customizer\Application\Services\OverrideValidator;
use Modules\Platform\Localization\Customizer\Application\Services\TenantTranslationChangePublisher;
use Modules\Platform\Localization\Customizer\Domain\Enums\CustomizerLocale;
use Modules\Platform\Localization\Customizer\Domain\Exceptions\OverrideBatchRejectedException;
use Modules\Platform\Localization\Customizer\Infrastructure\Persistence\OverrideRepository;

final class ImportTenantTranslationOverridesHandler
{
    public function __construct(
        private readonly OverrideValidator $validator,
        private readonly OverrideRepository $overrides,
        private readonly TenantTranslationChangePublisher $publisher,
    ) {}

    /**
     * Every row passes the placeholder validator and the fiscal protection. The valid rows (and the acknowledged fiscal-label rows)
     * are committed atomically; the others come back with their reason. A later row for the same locale and key wins.
     *
     * @return array{dry_run: bool, summary: array<string, int>, valid: list<array<string, mixed>>, warnings: list<array<string, mixed>>, rejected: list<array<string, mixed>>, bundles: array<string, array{version_hash: string, etag: string}>}
     *
     * @throws OverrideBatchRejectedException in strict mode when any row is refused
     */
    public function __invoke(ImportTenantTranslationOverridesCommand $command): array
    {
        $latest = [];

        foreach ($command->rows as $row) {
            $latest[$row['locale_code'].'|'.$row['resource_key']] = $row;
        }

        $valid = [];
        $warnings = [];
        $rejected = [];
        $applicable = [];

        foreach ($latest as $row) {
            $locale = CustomizerLocale::tryFromLoose($row['locale_code']);

            if (! $locale instanceof CustomizerLocale) {
                $rejected[] = ['resource_key' => $row['resource_key'], 'locale_code' => $row['locale_code'], 'value' => $row['value'], 'status' => OverrideVerdict::REJECTED, 'reason' => 'unsupported_locale', 'errors' => []];

                continue;
            }

            $verdict = $this->validator->validate($row['resource_key'], $locale, $row['value'], $command->acknowledgeFiscalWarning);
            $payload = $verdict->toArray() + ['default_system_value' => $verdict->defaultValue, 'will_apply' => ! $verdict->isRejected()];

            if ($verdict->status === OverrideVerdict::VALID) {
                $valid[] = $payload;
                $applicable[] = $verdict;
            } elseif ($verdict->status === OverrideVerdict::WARNING) {
                $warnings[] = $payload;
                $applicable[] = $verdict;
            } elseif ($verdict->reason === 'fiscal_acknowledgement_required') {
                $warnings[] = $payload;
            } else {
                $rejected[] = $payload;
            }
        }

        $refused = array_values(array_filter($warnings, static fn (array $row): bool => $row['will_apply'] === false));

        if ($command->strict && ($rejected !== [] || $refused !== [])) {
            throw new OverrideBatchRejectedException([...$rejected, ...$refused]);
        }

        $bundles = [];
        $applied = 0;

        if (! $command->dryRun && $applicable !== []) {
            $result = DB::transaction(fn (): array => $this->overrides->apply($command->tenantId, $applicable, $command->userId, 'import'));
            $touched = array_merge($result['saved'], $result['reset']);
            $applied = count($result['saved']) + count($result['reset']);

            if ($touched !== []) {
                $bundles = $this->publisher->publish(
                    $command->tenantId,
                    array_map(static fn (string $code): CustomizerLocale => CustomizerLocale::from($code), array_values(array_unique(array_map(static fn (array $pair): string => $pair['locale'], $touched)))),
                    array_map(static fn (array $pair): string => $pair['key'], $touched),
                );
            }
        }

        return [
            'dry_run' => $command->dryRun,
            'summary' => [
                'total' => count($latest),
                'valid' => count($valid),
                'warnings' => count($warnings),
                'rejected' => count($rejected),
                'applied' => $applied,
            ],
            'valid' => $valid,
            'warnings' => $warnings,
            'rejected' => [...$rejected],
            'bundles' => $bundles,
        ];
    }
}
