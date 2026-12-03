<?php

declare(strict_types=1);

namespace Modules\CustomFields\Application\Print;

use Illuminate\Support\Facades\Validator;
use Illuminate\Validation\Rule;
use Illuminate\Validation\ValidationException;
use Modules\CustomFields\Application\Services\CustomFieldCatalog;
use Modules\CustomFields\Application\Services\CustomFieldsDictionary;
use Modules\CustomFields\Domain\Enums\CustomFieldEntity;
use Modules\CustomFields\Http\Requests\SavePrintTemplateRequest;
use Modules\CustomFields\Models\PrintTemplate;

/**
 * Versioned JSON export and import of print templates, to share a template between companies. The envelope carries the layout, styles and blocks plus the
 * custom field bindings (key, label, type) the blocks read, so the importing company is told which custom fields it still has to define. Imports are
 * validated with the rules of a normal save, never carry the default or system flags and resolve a code conflict by skipping, renaming or replacing.
 */
final class TemplatePortability
{
    public const string FORMAT = 'fatturafacile.print-template';

    public const int SCHEMA_VERSION = 1;

    private const array FIELDS = ['document_type', 'code', 'name', 'description', 'language', 'brand', 'product_line', 'page_format', 'orientation', 'margins', 'fonts', 'palette', 'blocks', 'custom_css'];

    public function __construct(
        private readonly PrintTemplateService $templates,
        private readonly CustomFieldCatalog $catalog,
        private readonly CustomFieldsDictionary $dictionary,
    ) {}

    /**
     * @return array<string, mixed>
     */
    public function export(PrintTemplate $template): array
    {
        return [
            'format' => self::FORMAT,
            'schema_version' => self::SCHEMA_VERSION,
            'exported_at' => now()->toIso8601String(),
            'template' => $template->only(self::FIELDS),
            'custom_field_bindings' => $this->bindings((array) $template->blocks),
        ];
    }

    /**
     * @param  array<string, mixed>  $envelope
     * @return array{status: string, template: PrintTemplate, warnings: list<array<string, mixed>>}
     */
    public function import(array $envelope, string $strategy = 'rename'): array
    {
        if (($envelope['format'] ?? null) !== self::FORMAT) {
            throw ValidationException::withMessages(['envelope' => $this->dictionary->error('import_format')]);
        }

        $version = $envelope['schema_version'] ?? null;

        if (! is_int($version) || $version > self::SCHEMA_VERSION || $version < 1) {
            throw ValidationException::withMessages(['envelope' => $this->dictionary->error('import_version')]);
        }

        $payload = array_intersect_key((array) ($envelope['template'] ?? []), array_flip(self::FIELDS));
        $rules = (new SavePrintTemplateRequest)->rules();
        $rules['document_type'] = ['required', Rule::in(PrintTemplate::DOCUMENT_TYPES)];

        if (Validator::make($payload, $rules)->fails()) {
            throw ValidationException::withMessages(['envelope' => $this->dictionary->error('import_invalid')]);
        }

        if (BlockRegistry::unsupported((string) $payload['document_type'], (array) ($payload['blocks'] ?? [])) !== []) {
            throw ValidationException::withMessages(['envelope' => $this->dictionary->error('import_invalid')]);
        }

        $warnings = $this->missingFields((array) ($envelope['custom_field_bindings'] ?? []), (string) $payload['document_type']);
        $code = (string) ($payload['code'] ?? '') !== '' ? (string) $payload['code'] : $this->templates->slug((string) $payload['name']);
        $existing = PrintTemplate::query()->where('document_type', $payload['document_type'])->where('code', $code)->where('is_system', false)->first();

        if ($existing !== null && $strategy === 'skip') {
            return ['status' => 'skipped', 'template' => $existing, 'warnings' => $warnings];
        }

        if ($existing !== null && $strategy === 'replace') {
            return ['status' => 'replaced', 'template' => $this->templates->update($existing, [...$payload, 'is_default' => false]), 'warnings' => $warnings];
        }

        return ['status' => 'created', 'template' => $this->templates->create([...$payload, 'code' => $code, 'is_default' => false, 'is_active' => true]), 'warnings' => $warnings];
    }

    /**
     * @param  list<array<string, mixed>>  $blocks
     * @return list<array<string, mixed>>
     */
    private function bindings(array $blocks): array
    {
        $keys = [];

        foreach ($blocks as $block) {
            foreach ((array) ($block['props']['custom_fields'] ?? []) as $key) {
                $keys[CustomFieldEntity::Customer->value][(string) $key] = true;
            }

            $text = (string) ($block['props']['html'] ?? '');

            if (preg_match_all('/\{\{[^}]*?\bcustom\.([a-z][a-z0-9_]*)/', $text, $matches) > 0) {
                foreach ($matches[1] as $key) {
                    $keys['document'][$key] = true;
                }
            }

            if (preg_match_all('/\{\{[^}]*?customer\.custom_fields\.([a-z][a-z0-9_]*)/', $text, $matches) > 0) {
                foreach ($matches[1] as $key) {
                    $keys[CustomFieldEntity::Customer->value][$key] = true;
                }
            }
        }

        $bindings = [];

        foreach ($keys as $scope => $names) {
            foreach (array_keys($names) as $key) {
                $definition = $scope === 'document' ? null : $this->catalog->find(CustomFieldEntity::from($scope), (string) $key);
                $bindings[] = ['scope' => $scope, 'key' => (string) $key, 'label' => $definition?->label, 'type' => $definition?->type];
            }
        }

        return $bindings;
    }

    /**
     * @param  array<int, mixed>  $bindings
     * @return list<array<string, mixed>>
     */
    private function missingFields(array $bindings, string $documentType): array
    {
        $warnings = [];

        foreach ($bindings as $binding) {
            if (! is_array($binding) || ! isset($binding['scope'], $binding['key'])) {
                continue;
            }

            $entity = CustomFieldEntity::tryFrom($binding['scope'] === 'document' ? $documentType : (string) $binding['scope']);

            if ($entity === null || $this->catalog->find($entity, (string) $binding['key']) === null) {
                $warnings[] = ['code' => 'missing_custom_field', 'entity' => $entity->value ?? (string) $binding['scope'], 'key' => (string) $binding['key']];
            }
        }

        return $warnings;
    }
}
