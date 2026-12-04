<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Models;

use Enterprise\Foundation\Concerns\HasUuidV7;
use Illuminate\Database\Eloquent\Model;

/**
 * One localized text of the demo screens (login launcher, persona switcher banner, reset dialog, sink-hole drawer, sandbox administration). The texts live
 * in the database, written by SandboxProvisioningReferenceSeeder, and reach the SPA in the answers of the API: the frontend keeps none of them.
 *
 * @property string $id
 * @property string $content_group
 * @property string $content_key
 * @property string $locale
 * @property string $text
 */
final class DemoUiContent extends Model
{
    use HasUuidV7;

    protected $table = 'demo_ui_contents';

    protected $guarded = ['id', 'created_at', 'updated_at'];
}
