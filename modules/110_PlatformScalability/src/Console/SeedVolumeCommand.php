<?php

declare(strict_types=1);

namespace Modules\PlatformScalability\Console;

use App\Models\Tenant;
use Illuminate\Console\Command;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;

/**
 * php artisan scalability:seed-volume --tenant=<id> [--contacts=20000] [--products=10000]: loads enterprise sized data into a tenant with multi-row
 * inserts (the volume the benchmark runs against). Never runs in production; the rows are marked (SEED-VOL- sku, seed-vol- e-mail) and removed again
 * with --purge.
 */
final class SeedVolumeCommand extends Command
{
    protected $signature = 'scalability:seed-volume {--tenant= : Tenant id} {--contacts= : Number of contacts} {--products= : Number of products} {--purge : Remove the seeded rows instead}';

    protected $description = 'Seeds (or purges) enterprise sized contacts and products in a tenant for load tests';

    public function handle(): int
    {
        if (app()->isProduction()) {
            $this->error('This command never runs in production.');

            return self::FAILURE;
        }

        $tenant = Tenant::query()->withoutGlobalScopes()->find((string) $this->option('tenant'));

        if (! $tenant instanceof Tenant) {
            $this->error('Pass an existing tenant with --tenant=<id>.');

            return self::FAILURE;
        }

        if ($this->option('purge')) {
            DB::table('contacts')->where('tenant_id', $tenant->getKey())->where('email', 'like', 'seed-vol-%')->delete();
            DB::table('products')->where('tenant_id', $tenant->getKey())->where('sku', 'like', 'SEED-VOL-%')->delete();
            $this->info('Seeded rows removed.');

            return self::SUCCESS;
        }

        $volumes = (array) config('scalability.benchmark.volumes', []);
        $contacts = (int) ($this->option('contacts') ?: ($volumes['contacts'] ?? 20_000));
        $products = (int) ($this->option('products') ?: ($volumes['products'] ?? 10_000));

        $this->load('contacts', $contacts, fn (int $i, string $now): array => [
            'id' => (string) Str::uuid7(), 'tenant_id' => $tenant->getKey(), 'type' => $i % 5 === 0 ? 'supplier' : 'customer', 'country' => $i % 7 === 0 ? 'CH' : 'IT',
            'company_name' => 'Seed Volume Company '.$i, 'email' => 'seed-vol-'.$i.'@example.test', 'vat_number' => 'SV'.str_pad((string) $i, 9, '0', STR_PAD_LEFT),
            'created_at' => $now, 'updated_at' => $now,
        ]);
        $this->load('products', $products, fn (int $i, string $now): array => [
            'id' => (string) Str::uuid7(), 'tenant_id' => $tenant->getKey(), 'sku' => 'SEED-VOL-'.str_pad((string) $i, 7, '0', STR_PAD_LEFT), 'name' => 'Seed Volume Product '.$i,
            'unit_measure' => 'PZ', 'cost_price' => 10, 'sale_price' => 15 + ($i % 50), 'tax_rate' => 22, 'track_inventory' => 1, 'is_active' => 1, 'created_at' => $now, 'updated_at' => $now,
        ]);

        return self::SUCCESS;
    }

    /**
     * @param  callable(int, string): array<string, mixed>  $row
     */
    private function load(string $table, int $count, callable $row): void
    {
        $now = now()->toDateTimeString();
        $buffer = [];

        for ($i = 1; $i <= $count; $i++) {
            $buffer[] = $row($i, $now);

            if (count($buffer) >= 500) {
                DB::table($table)->insert($buffer);
                $buffer = [];
            }
        }

        if ($buffer !== []) {
            DB::table($table)->insert($buffer);
        }

        $this->info("Seeded {$count} rows in {$table}.");
    }
}
