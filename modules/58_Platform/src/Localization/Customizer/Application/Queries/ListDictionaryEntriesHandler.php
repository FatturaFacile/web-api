<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Customizer\Application\Queries;

use Illuminate\Database\Query\Builder;
use Illuminate\Support\Facades\DB;
use Modules\Platform\Localization\Customizer\Domain\Contracts\ITranslationProtectionStrategy;
use Modules\Platform\Localization\Customizer\Domain\Enums\CustomizerLocale;
use Modules\Platform\Localization\Customizer\Domain\Services\IcuPlaceholderValidator;
use Modules\Platform\Localization\Customizer\Domain\Services\ModuleScopeResolver;
use Modules\Platform\Localization\Customizer\Infrastructure\Persistence\OverrideRepository;
use Modules\Platform\Localization\Customizer\Infrastructure\Persistence\TenantBundleCompiler;
use Modules\Platform\Localization\Customizer\Infrastructure\Persistence\TenantLayerResolver;
use Modules\Platform\Localization\Infrastructure\Cache\DictionaryCache;
use Modules\Platform\Localization\Infrastructure\Persistence\DictionaryBuilder;

final class ListDictionaryEntriesHandler
{
    private const string ESCAPE = " ESCAPE '\\'";

    public function __construct(
        private readonly DictionaryCache $cache,
        private readonly DictionaryBuilder $builder,
        private readonly TenantBundleCompiler $compiler,
        private readonly TenantLayerResolver $layers,
        private readonly OverrideRepository $overrides,
        private readonly ITranslationProtectionStrategy $protection,
        private readonly IcuPlaceholderValidator $placeholders,
    ) {}

    /**
     * @return array{rows: list<array<string, mixed>>, total: int, current_page: int, per_page: int, last_page: int, modules: list<string>}
     */
    public function __invoke(ListDictionaryEntriesQuery $query): array
    {
        $perPage = max(1, min(200, $query->perPage));
        $page = max(1, $query->page);

        $base = $this->universe($query);
        $total = (int) (clone $base)->distinct()->count('key');
        $keys = $base->select('key')->distinct()->orderBy('key')->forPage($page, $perPage)->pluck('key')->map(static fn (mixed $key): string => (string) $key)->all();

        return [
            'rows' => $keys === [] ? [] : $this->rows($query, $keys),
            'total' => $total,
            'current_page' => $page,
            'per_page' => $perPage,
            'last_page' => max(1, (int) ceil($total / $perPage)),
            'modules' => $this->modules(),
        ];
    }

    private function universe(ListDictionaryEntriesQuery $query): Builder
    {
        $base = DB::table('translations')->whereNull('tenant_id')->whereNull('deleted_at')->where('locale', 'en');

        if ($query->key !== null && $query->key !== '') {
            $base->where('key', $query->key);
        }

        if ($query->search !== null && trim($query->search) !== '') {
            $like = '%'.$this->escape(mb_strtolower(trim($query->search))).'%';
            $tenantId = $query->tenantId;

            $base->where(function (Builder $q) use ($like, $tenantId): void {
                $q->whereRaw('LOWER(translations.key) LIKE ?'.self::ESCAPE, [$like])
                    ->orWhereRaw('LOWER(translations.value) LIKE ?'.self::ESCAPE, [$like])
                    ->orWhereIn('translations.key', static fn (Builder $sub) => $sub->select('ts.key')->from('translations as ts')->whereNull('ts.tenant_id')->whereNull('ts.deleted_at')->whereRaw('LOWER(ts.value) LIKE ?'.self::ESCAPE, [$like]))
                    ->orWhereIn('translations.key', static fn (Builder $sub) => $sub->select('resource_key')->from('tenant_translation_overrides')->where('tenant_id', $tenantId)->whereRaw('LOWER(custom_tenant_value) LIKE ?'.self::ESCAPE, [$like]));
            });
        }

        if ($query->moduleScope !== null && $query->moduleScope !== '') {
            $prefix = $this->escape(mb_strtolower($query->moduleScope)).'.%';
            $scope = $query->moduleScope;

            $base->where(function (Builder $q) use ($prefix, $scope): void {
                $q->whereRaw('LOWER(translations.key) LIKE ?'.self::ESCAPE, [$prefix])
                    ->orWhereIn('translations.key', static fn (Builder $sub) => $sub->select('ts.key')->from('translations as ts')->whereNull('ts.tenant_id')->where('ts.module_scope', $scope));
            });
        }

        if ($query->overriddenOnly) {
            $tenantId = $query->tenantId;
            $code = $query->locale?->value;

            $base->whereIn('translations.key', static function (Builder $sub) use ($tenantId, $code): void {
                $sub->select('resource_key')->from('tenant_translation_overrides')->where('tenant_id', $tenantId);

                if ($code !== null) {
                    $sub->where('locale_code', $code);
                }
            });
        }

        if ($query->fiscalProtected) {
            $base->whereIn('translations.key', static fn (Builder $sub) => $sub->select('ts.key')->from('translations as ts')->whereNull('ts.tenant_id')->where(static fn (Builder $q) => $q->where('ts.is_locked', true)->orWhereNotNull('ts.protection_mode')));
        }

        return $base;
    }

    /**
     * @param  list<string>  $keys
     * @return list<array<string, mixed>>
     */
    private function rows(ListDictionaryEntriesQuery $query, array $keys): array
    {
        $codes = $query->locale instanceof CustomizerLocale ? [$query->locale] : CustomizerLocale::cases();
        $decisions = $this->protection->decideMany($keys);
        $scopes = DB::table('translations')->whereNull('tenant_id')->whereNotNull('module_scope')->whereIn('key', $keys)->distinct()->pluck('module_scope', 'key');
        $english = $this->system(CustomizerLocale::EnUs);

        $perLocale = [];

        foreach ($codes as $code) {
            $perLocale[$code->value] = [
                'system' => $this->system($code),
                'effective' => $this->compiler->compile($query->tenantId, $code)['entries'],
                'overrides' => $this->overrides->rows($query->tenantId, $code->value, $keys),
                'presets' => $this->layers->presetEntries($query->tenantId, $code),
            ];
        }

        $rows = [];

        foreach ($keys as $key) {
            $locales = [];
            $overridden = false;

            foreach ($codes as $code) {
                $layer = $perLocale[$code->value];
                $system = $layer['system'][$key] ?? null;
                $effective = $layer['effective'][$key] ?? $system;
                $changed = $effective !== null && $effective !== $system;
                $origin = match (true) {
                    isset($layer['overrides'][$key]) => 'override',
                    $changed && isset($layer['presets'][$key]) => 'preset',
                    $changed => 'legacy',
                    default => 'system',
                };

                $overridden = $overridden || $changed;
                $locales[$code->value] = ['system' => $system, 'custom' => $changed ? $effective : null, 'effective' => $effective, 'is_overridden' => $changed, 'origin' => $origin];
            }

            $decision = $decisions[$key];
            $default = $english[$key] ?? null;

            $rows[] = [
                'resource_key' => $key,
                'module_scope' => ModuleScopeResolver::forKey($key, isset($scopes[$key]) ? (string) $scopes[$key] : null),
                'is_fiscal_protected' => $decision->isProtected(),
                'protection_mode' => $decision->mode?->clientName(),
                'protection_reason_key' => $decision->reasonKey,
                'placeholders' => $default === null ? [] : $this->placeholders->placeholders($default),
                'is_overridden' => $overridden,
                'locales' => $locales,
            ];
        }

        return $rows;
    }

    /**
     * @return array<string, string>
     */
    private function system(CustomizerLocale $code): array
    {
        $locale = $code->dictionaryLocale();

        return $this->cache->remember(null, $locale->value(), fn (): array => $this->builder->build(null, $locale))['entries'];
    }

    /**
     * The module scopes of the dictionary: the first segments of the keys that carry a protection or a stored scope, plus the common ones.
     *
     * @return list<string>
     */
    private function modules(): array
    {
        $scopes = DB::table('translations')->whereNull('tenant_id')->where('locale', 'en')->whereNull('deleted_at')->distinct()->pluck('group')->map(static fn (mixed $group): string => strtolower((string) $group))->unique()->sort()->values()->all();

        return array_values(array_filter($scopes, static fn (string $scope): bool => $scope !== ''));
    }

    private function escape(string $text): string
    {
        return str_replace(['\\', '%', '_'], ['\\\\', '\\%', '\\_'], $text);
    }
}
