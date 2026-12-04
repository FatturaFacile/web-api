<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Customizer\Application\Commands;

use Illuminate\Support\Facades\DB;
use InvalidArgumentException;
use Modules\Platform\Localization\Customizer\Application\Services\TenantTranslationChangePublisher;
use Modules\Platform\Localization\Customizer\Domain\Enums\CustomizerLocale;
use Modules\Platform\Localization\Customizer\Infrastructure\Persistence\OverrideRepository;

final class DeleteTenantTranslationOverrideHandler
{
    public function __construct(private readonly OverrideRepository $overrides, private readonly TenantTranslationChangePublisher $publisher) {}

    /**
     * @return array{deleted: int, locales: list<string>, keys: list<string>, bundles: array<string, array{version_hash: string, etag: string}>}
     */
    public function __invoke(DeleteTenantTranslationOverrideCommand $command): array
    {
        if (! $command->all && $command->keys === null && $command->moduleScope === null) {
            throw new InvalidArgumentException('A reset needs keys, a module scope or all=true.');
        }

        $locales = null;

        if ($command->localeCodes !== null) {
            $locales = array_values(array_filter(array_map(static fn (string $code): ?string => CustomizerLocale::tryFromLoose($code)?->value, $command->localeCodes)));
        }

        $removed = DB::transaction(fn (): array => $this->overrides->delete(
            $command->tenantId,
            $command->all ? null : $command->keys,
            $locales,
            $command->all ? null : $command->moduleScope,
        ));

        $codes = array_values(array_unique(array_map(static fn (array $row): string => $row['locale'], $removed)));
        $keys = array_values(array_unique(array_map(static fn (array $row): string => $row['key'], $removed)));

        $bundles = $removed === [] ? [] : $this->publisher->publish(
            $command->tenantId,
            array_map(static fn (string $code): CustomizerLocale => CustomizerLocale::from($code), $codes),
            $keys,
        );

        return ['deleted' => count($removed), 'locales' => $codes, 'keys' => $keys, 'bundles' => $bundles];
    }
}
