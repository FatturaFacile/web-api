<?php

declare(strict_types=1);

namespace Modules\CustomFields\Application\Print;

use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Illuminate\Validation\ValidationException;
use Modules\CustomFields\Application\Services\CustomFieldsDictionary;
use Modules\CustomFields\Models\PrintTemplate;

/**
 * Create, update, duplicate, default flag and delete of the print templates of the company. System templates are read only: a company duplicates one to
 * customise it. A default is unique per document type and scope (language, brand, product line).
 */
final class PrintTemplateService
{
    private const array COLUMNS = ['document_type', 'code', 'name', 'description', 'language', 'brand', 'product_line', 'page_format', 'orientation', 'margins', 'fonts', 'palette', 'blocks', 'custom_css', 'is_default', 'is_active'];

    public function __construct(private readonly CustomFieldsDictionary $dictionary) {}

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data): PrintTemplate
    {
        return DB::transaction(function () use ($data): PrintTemplate {
            $attributes = array_intersect_key($data, array_flip(self::COLUMNS));
            $code = (string) ($attributes['code'] ?? '') !== '' ? (string) $attributes['code'] : $this->slug((string) $attributes['name']);
            $attributes['code'] = $this->uniqueCode((string) $attributes['document_type'], $code);
            $attributes += ['is_default' => false, 'is_active' => true, 'blocks' => []];
            $attributes['is_system'] = false;
            $attributes['version'] = 1;

            $template = new PrintTemplate;
            $template->fill($attributes)->save();

            if ($template->is_default) {
                $this->claimDefault($template);
            }

            return $template->refresh();
        });
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(PrintTemplate $template, array $data): PrintTemplate
    {
        $this->assertEditable($template);

        return DB::transaction(function () use ($template, $data): PrintTemplate {
            $attributes = array_intersect_key($data, array_flip(self::COLUMNS));
            unset($attributes['document_type'], $attributes['code']);
            $template->fill($attributes);
            $template->version = $template->version + 1;
            $template->save();

            if ($template->is_default) {
                $this->claimDefault($template);
            }

            return $template->refresh();
        });
    }

    public function duplicate(PrintTemplate $template, ?string $name = null): PrintTemplate
    {
        $data = $template->only(self::COLUMNS);
        $data['name'] = $name ?? $template->name.' ('.$this->dictionary->text('CUSTOM_FIELDS.LBL.copy').')';
        $data['code'] = $this->slug((string) $data['name']);
        $data['is_default'] = false;

        return $this->create($data);
    }

    public function setDefault(PrintTemplate $template): PrintTemplate
    {
        if ($template->is_system) {
            // A system template becomes the default of the company through a copy that the company owns.
            $template = $this->duplicate($template);
        }

        return DB::transaction(function () use ($template): PrintTemplate {
            $template->forceFill(['is_default' => true, 'is_active' => true])->save();
            $this->claimDefault($template);

            return $template->refresh();
        });
    }

    public function delete(PrintTemplate $template): void
    {
        $this->assertEditable($template);
        $template->delete();
    }

    public function slug(string $name): string
    {
        $slug = Str::slug($name);

        return $slug === '' ? 'template' : mb_substr($slug, 0, 70);
    }

    private function assertEditable(PrintTemplate $template): void
    {
        if ($template->is_system || $template->tenant_id === null) {
            throw ValidationException::withMessages(['template' => $this->dictionary->error('system_template_readonly')]);
        }
    }

    private function claimDefault(PrintTemplate $template): void
    {
        PrintTemplate::query()
            ->where('document_type', $template->document_type)
            ->where('id', '!=', $template->id)
            ->where('is_system', false)
            ->where('language', $template->language)
            ->where('brand', $template->brand)
            ->where('product_line', $template->product_line)
            ->update(['is_default' => false]);
    }

    private function uniqueCode(string $documentType, string $code): string
    {
        $candidate = $code;
        $suffix = 2;

        while (PrintTemplate::withTrashed()->where('document_type', $documentType)->where('code', $candidate)->exists()) {
            $candidate = mb_substr($code, 0, 74).'-'.$suffix++;
        }

        return $candidate;
    }
}
