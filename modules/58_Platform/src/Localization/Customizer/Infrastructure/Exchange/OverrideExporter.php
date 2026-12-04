<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Customizer\Infrastructure\Exchange;

use DOMDocument;
use DOMElement;
use Illuminate\Support\Facades\DB;
use InvalidArgumentException;
use Modules\Platform\Localization\Customizer\Domain\Enums\CustomizerLocale;
use Modules\Platform\Localization\Customizer\Domain\Services\ModuleScopeResolver;
use Modules\Platform\Localization\Customizer\Infrastructure\Persistence\TenantBundleCompiler;
use Modules\Platform\Localization\Infrastructure\Cache\DictionaryCache;
use Modules\Platform\Localization\Infrastructure\Persistence\DictionaryBuilder;

/**
 * Exports the dictionary of a tenant as JSON, XLIFF (1.2 or 2.0: `<source>` is the system default, `<target>` the text of the tenant)
 * or CSV (UTF-8 with a byte order mark, so Excel opens it correctly). By default only the overrides; scope `all` exports every text
 * of the merged bundle, for a translator to work on.
 *
 * @phpstan-type ExportRow array{locale: string, key: string, module: string, source: string, target: string}
 */
final class OverrideExporter
{
    public function __construct(
        private readonly TenantBundleCompiler $compiler,
        private readonly DictionaryCache $cache,
        private readonly DictionaryBuilder $builder,
    ) {}

    /**
     * @return array{content: string, mime: string, filename: string, rows: int}
     */
    public function export(string $tenantId, string $format, ?CustomizerLocale $locale, ?string $module, string $scope = 'overrides', string $xliffVersion = '1.2'): array
    {
        $rows = $scope === 'all' ? $this->allRows($tenantId, $locale, $module) : $this->overrideRows($tenantId, $locale, $module);
        $stamp = now()->format('Ymd-His');

        return match (strtolower($format)) {
            'json' => ['content' => $this->json($tenantId, $rows), 'mime' => 'application/json', 'filename' => "translations-{$stamp}.json", 'rows' => count($rows)],
            'xliff', 'xlf' => ['content' => $xliffVersion === '2.0' ? $this->xliff20($rows, $locale) : $this->xliff12($rows), 'mime' => 'application/xliff+xml', 'filename' => "translations-{$stamp}.xlf", 'rows' => count($rows)],
            'csv' => ['content' => $this->csv($rows), 'mime' => 'text/csv; charset=UTF-8', 'filename' => "translations-{$stamp}.csv", 'rows' => count($rows)],
            default => throw new InvalidArgumentException("Unsupported export format [{$format}]."),
        };
    }

    /**
     * @return list<ExportRow>
     */
    private function overrideRows(string $tenantId, ?CustomizerLocale $locale, ?string $module): array
    {
        $query = DB::table('tenant_translation_overrides')->where('tenant_id', $tenantId)->orderBy('locale_code')->orderBy('resource_key');

        if ($locale instanceof CustomizerLocale) {
            $query->where('locale_code', $locale->value);
        }

        if ($module !== null && $module !== '') {
            $query->where('module_scope', $module);
        }

        return $query->get(['locale_code', 'resource_key', 'module_scope', 'default_system_value', 'custom_tenant_value'])
            ->map(static fn (object $row): array => [
                'locale' => (string) $row->locale_code,
                'key' => (string) $row->resource_key,
                'module' => (string) $row->module_scope,
                'source' => (string) $row->default_system_value,
                'target' => (string) $row->custom_tenant_value,
            ])->all();
    }

    /**
     * @return list<ExportRow>
     */
    private function allRows(string $tenantId, ?CustomizerLocale $only, ?string $module): array
    {
        $rows = [];

        foreach ($only instanceof CustomizerLocale ? [$only] : CustomizerLocale::cases() as $locale) {
            $dictionary = $locale->dictionaryLocale();
            $system = $this->cache->remember(null, $dictionary->value(), fn (): array => $this->builder->build(null, $dictionary))['entries'];
            $effective = $this->compiler->compile($tenantId, $locale)['entries'];

            foreach ($effective as $key => $target) {
                $scope = ModuleScopeResolver::forKey((string) $key);

                if ($module !== null && $module !== '' && $scope !== strtolower($module)) {
                    continue;
                }

                $rows[] = ['locale' => $locale->value, 'key' => (string) $key, 'module' => $scope, 'source' => $system[$key] ?? '', 'target' => $target];
            }
        }

        return $rows;
    }

    /**
     * @param  list<ExportRow>  $rows
     */
    private function json(string $tenantId, array $rows): string
    {
        $locales = [];

        foreach ($rows as $row) {
            $locales[$row['locale']][$row['key']] = ['source' => $row['source'], 'target' => $row['target'], 'module' => $row['module']];
        }

        return (string) json_encode([
            'tenant_id' => $tenantId,
            'exported_at' => now()->toIso8601String(),
            'locales' => (object) array_map(static fn (array $entries): object => (object) $entries, $locales),
        ], JSON_UNESCAPED_UNICODE | JSON_UNESCAPED_SLASHES | JSON_PRETTY_PRINT);
    }

    /**
     * @param  list<ExportRow>  $rows
     */
    private function xliff12(array $rows): string
    {
        $document = new DOMDocument('1.0', 'UTF-8');
        $document->formatOutput = true;
        $root = $document->createElement('xliff');
        $root->setAttribute('version', '1.2');
        $root->setAttribute('xmlns', 'urn:oasis:names:tc:xliff:document:1.2');
        $document->appendChild($root);

        $byLocale = [];

        foreach ($rows as $row) {
            $byLocale[$row['locale']][] = $row;
        }

        foreach ($byLocale as $locale => $localeRows) {
            $file = $document->createElement('file');
            $file->setAttribute('original', 'tenant-translations');
            $file->setAttribute('datatype', 'plaintext');
            $file->setAttribute('source-language', 'en-US');
            $file->setAttribute('target-language', (string) $locale);
            $body = $document->createElement('body');
            $file->appendChild($body);
            $root->appendChild($file);

            foreach ($localeRows as $row) {
                $unit = $document->createElement('trans-unit');
                $unit->setAttribute('id', $row['key']);
                $unit->setAttribute('resname', $row['key']);
                $unit->appendChild($this->text($document, 'source', $row['source']));
                $unit->appendChild($this->text($document, 'target', $row['target']));
                $body->appendChild($unit);
            }
        }

        return (string) $document->saveXML();
    }

    /**
     * XLIFF 2.0 has one target language per document: the export of a single locale.
     *
     * @param  list<ExportRow>  $rows
     */
    private function xliff20(array $rows, ?CustomizerLocale $locale): string
    {
        $document = new DOMDocument('1.0', 'UTF-8');
        $document->formatOutput = true;
        $root = $document->createElement('xliff');
        $root->setAttribute('version', '2.0');
        $root->setAttribute('xmlns', 'urn:oasis:names:tc:xliff:document:2.0');
        $root->setAttribute('srcLang', 'en-US');
        $root->setAttribute('trgLang', $locale instanceof CustomizerLocale ? $locale->value : ($rows[0]['locale'] ?? 'en-US'));
        $document->appendChild($root);

        $file = $document->createElement('file');
        $file->setAttribute('id', 'tenant-translations');
        $root->appendChild($file);

        foreach ($rows as $row) {
            $unit = $document->createElement('unit');
            $unit->setAttribute('id', $row['key']);
            $segment = $document->createElement('segment');
            $segment->appendChild($this->text($document, 'source', $row['source']));
            $segment->appendChild($this->text($document, 'target', $row['target']));
            $unit->appendChild($segment);
            $file->appendChild($unit);
        }

        return (string) $document->saveXML();
    }

    private function text(DOMDocument $document, string $name, string $value): DOMElement
    {
        $element = $document->createElement($name);
        $element->appendChild($document->createTextNode($value));

        return $element;
    }

    /**
     * @param  list<ExportRow>  $rows
     */
    private function csv(array $rows): string
    {
        $stream = fopen('php://temp', 'r+');

        if ($stream === false) {
            return '';
        }

        fputcsv($stream, ['locale', 'key', 'module', 'source', 'target'], ',', '"', '');

        foreach ($rows as $row) {
            fputcsv($stream, [$row['locale'], $row['key'], $row['module'], $row['source'], $row['target']], ',', '"', '');
        }

        rewind($stream);
        $content = (string) stream_get_contents($stream);
        fclose($stream);

        return "\xEF\xBB\xBF".$content;
    }
}
