<?php

declare(strict_types=1);

namespace Database\Seeders;

use App\Services\Tenancy\TenantContext;
use Illuminate\Database\Seeder;
use Modules\Documents\Models\DmsTag;

/**
 * Global catalogue of the document management module (Issue #210): the system tags every company finds in its dossiers,
 * shared and read-only for them. Tag names are language-neutral codes (the labels of categories, signature states and
 * origins are seeded in DmsDossierFrontendTranslations). Idempotent by name.
 */
final class DmsReferenceSeeder extends Seeder
{
    /**
     * @var array<string, string>
     */
    private const array SystemTags = [
        'signed' => '#52c41a',
        'to-sign' => '#1677ff',
        'to-review' => '#faad14',
        'mobile-capture' => '#722ed1',
        'ocr-checked' => '#13c2c2',
        'confidential' => '#f5222d',
    ];

    public function run(): void
    {
        app(TenantContext::class)->runWithoutTenant(function (): void {
            foreach (self::SystemTags as $name => $color) {
                DmsTag::query()->firstOrCreate(['tenant_id' => null, 'name' => $name], ['color' => $color]);
            }
        });
    }
}
