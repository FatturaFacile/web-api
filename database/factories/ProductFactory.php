<?php

declare(strict_types=1);

namespace Database\Factories;

use App\Models\Product;
use Illuminate\Database\Eloquent\Factories\Factory;
use Illuminate\Support\Str;

/**
 * @extends Factory<Product>
 */
final class ProductFactory extends Factory
{
    protected $model = Product::class;

    /**
     * @return array<string, mixed>
     */
    public function definition(): array
    {
        return [
            'id' => (string) Str::uuid7(),
            'tenant_id' => null,
            'sku' => 'SKU-'.strtoupper(Str::random(8)),
            'name' => $this->faker->words(3, true),
            'unit_measure' => 'PZ',
            'cost_price' => 10.00,
            'sale_price' => 15.00,
            'tax_rate' => 22,
            'track_inventory' => true,
            'is_active' => true,
        ];
    }
}
