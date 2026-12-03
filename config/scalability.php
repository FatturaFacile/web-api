<?php

declare(strict_types=1);
use App\Models\Contact;
use App\Models\Invoice;
use App\Models\Product;
use App\Models\Tenant;
use Modules\PlatformScalability\Models\ScalePlan;

/*
|--------------------------------------------------------------------------
| Performance, caching, queues and scalability (Mod 264)
|--------------------------------------------------------------------------
|
| queues: the named queues and what runs on them (deploy/supervisor/erp-workers.conf starts one pool per queue).
| plans: built-in limits used when the scale_plans table has no row for the plan code of the tenant (the seeded rows win).
| budgets: performance budgets per request class. p95_ms is the target checked by the benchmark command; max_queries and
|          max_ms are the thresholds the PerformanceBudgetMonitor flags in the log and in the X-Perf-* headers.
| cache: tenant scoped, versioned keys (no cache tags needed, so every store works; Redis in production).
| streaming: chunk size of the memory flat exports and the hard ceiling of rows of one synchronous stream.
|
*/

return [
    'queues' => [
        'default' => ['purpose' => 'General jobs', 'tries' => 3, 'timeout' => 120],
        'reports' => ['purpose' => 'Heavy reports and exports', 'tries' => 2, 'timeout' => 900],
        'imports' => ['purpose' => 'Bulk imports (CSV, XML)', 'tries' => 2, 'timeout' => 900],
        'notifications-dispatch' => ['purpose' => 'Bulk e-mail and notification dispatch', 'tries' => 5, 'timeout' => 120],
        'fiscal-transmissions' => ['purpose' => 'SDI, PEC and other fiscal transmissions', 'tries' => 5, 'timeout' => 300],
    ],

    'rate_limit' => ['enabled' => (bool) env('SCALABILITY_RATE_LIMIT', true)],

    'backoff_seconds' => [10, 60, 300, 900],

    'tasks' => [
        'disk' => env('SCALABILITY_TASK_DISK', env('FILESYSTEM_DISK', 'local')),
        'directory' => 'background-tasks',
        'retention_days' => (int) env('SCALABILITY_TASK_RETENTION_DAYS', 30),
        'progress_flush_every' => 100,
        'max_queued' => 50,
        'max_error_rows' => 1000,
        'max_upload_kb' => 51_200,
    ],

    'streaming' => [
        'chunk_size' => 1000,
        'max_sync_rows' => 200_000,
        'default_page_size' => 25,
        'max_page_size' => 200,
    ],

    'cache' => [
        'prefix' => 'tc',
        'default_ttl' => 600,
        'lock_seconds' => 15,
        'lock_wait_seconds' => 5,
        'groups' => [
            'settings' => 3600,
            'lookups' => 3600,
            'localization' => 3600,
            'permissions' => 600,
            'fiscal' => 3600,
            'dashboard' => 120,
        ],
        // Model => the cache groups a write on it makes stale.
        'invalidate_on' => [
            Tenant::class => ['settings', 'permissions', 'fiscal', 'dashboard'],
            Contact::class => ['dashboard'],
            Product::class => ['dashboard', 'lookups'],
            Invoice::class => ['dashboard'],
            ScalePlan::class => ['settings'],
        ],
    ],

    'plans' => [
        'default' => ['api_requests_per_minute' => 600, 'api_requests_per_user_per_minute' => 300, 'concurrent_heavy_jobs' => 2, 'max_batch_rows' => 50_000, 'max_payload_kb' => 10_240, 'max_export_rows' => 1_000_000],
        'starter' => ['api_requests_per_minute' => 300, 'api_requests_per_user_per_minute' => 120, 'concurrent_heavy_jobs' => 1, 'max_batch_rows' => 5_000, 'max_payload_kb' => 2_048, 'max_export_rows' => 100_000],
        'business' => ['api_requests_per_minute' => 900, 'api_requests_per_user_per_minute' => 300, 'concurrent_heavy_jobs' => 3, 'max_batch_rows' => 50_000, 'max_payload_kb' => 10_240, 'max_export_rows' => 1_000_000],
        'enterprise' => ['api_requests_per_minute' => 3000, 'api_requests_per_user_per_minute' => 600, 'concurrent_heavy_jobs' => 6, 'max_batch_rows' => 500_000, 'max_payload_kb' => 51_200, 'max_export_rows' => 10_000_000],
    ],

    'budgets' => [
        'enabled' => (bool) env('PERF_BUDGET_ENABLED', true),
        'log_channel' => env('PERF_BUDGET_LOG_CHANNEL'),
        'classes' => [
            'read' => ['p95_ms' => 300, 'max_ms' => 800, 'max_queries' => 30],
            'write' => ['p95_ms' => 600, 'max_ms' => 1500, 'max_queries' => 60],
            'cached' => ['p95_ms' => 80, 'max_ms' => 250, 'max_queries' => 6],
            'report' => ['p95_ms' => 2500, 'max_ms' => 6000, 'max_queries' => 120],
        ],
    ],

    'benchmark' => [
        'volumes' => ['contacts' => 20_000, 'products' => 10_000],
        'iterations' => 30,
        'endpoints' => [
            ['name' => 'contacts page (offset)', 'path' => '/api/v1/platform/data/contacts?per_page=50&sort=company_name&direction=asc', 'class' => 'read'],
            ['name' => 'contacts page (cursor)', 'path' => '/api/v1/platform/data/contacts?per_page=50&pagination=cursor', 'class' => 'read'],
            ['name' => 'contacts search', 'path' => '/api/v1/platform/data/contacts?search=seed%20volume%20company%201&per_page=25', 'class' => 'read'],
            ['name' => 'products page', 'path' => '/api/v1/platform/data/products?per_page=50&sort=sku&direction=asc', 'class' => 'read'],
            ['name' => 'tasks list', 'path' => '/api/v1/platform/tasks', 'class' => 'read'],
            ['name' => 'limits (cached)', 'path' => '/api/v1/platform/limits', 'class' => 'cached'],
            ['name' => 'dashboard KPIs (cached)', 'path' => '/api/v1/platform/dashboard-kpis', 'class' => 'cached'],
        ],
    ],

    'stateless' => [
        // Drivers that tie state to one container filesystem or process: flagged by scalability:stateless-audit in production.
        'forbidden' => ['session' => ['file', 'array'], 'cache' => ['file', 'array'], 'queue' => ['sync'], 'filesystem' => ['local']],
    ],
];
