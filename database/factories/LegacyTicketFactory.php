<?php

declare(strict_types=1);

namespace Database\Factories;

use App\Models\Contact;
use App\Models\Tenant;
use App\Models\Ticket;
use Illuminate\Database\Eloquent\Factories\Factory;
use Illuminate\Support\Str;

/**
 * Support tickets of the core `tickets` table (the service desk of Service Management has its own TicketFactory).
 *
 * @extends Factory<Ticket>
 */
final class LegacyTicketFactory extends Factory
{
    protected $model = Ticket::class;

    /**
     * @return array<string, mixed>
     */
    public function definition(): array
    {
        return [
            'id' => (string) Str::uuid7(),
            'tenant_id' => Tenant::factory(),
            'client_id' => static fn (array $attributes): string => (string) Contact::factory()->create(['tenant_id' => $attributes['tenant_id']])->id,
            'subject' => $this->faker->sentence(4),
            'description' => $this->faker->paragraph(),
            'priority' => 'medium',
            'status' => 'open',
        ];
    }
}
