<?php

declare(strict_types=1);

use App\Infrastructure\Procurement\Rfq\Mail\RfqInvitationMail;
use App\Models\Contact;
use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Routing\Middleware\ThrottleRequests;
use Illuminate\Support\Facades\Mail;
use Modules\Procurement\Models\Supplier;
use Modules\SupplierPortal\Models\SupplierPortalUser;
use Modules\SupplierPortal\Notifications\RfqInvitationPortalNotification;

require_once __DIR__.'/ProcurementEnterpriseFixtures.php';
require_once __DIR__.'/../SupplierPortal/Qualification/Support/QualificationHelpers.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    Mail::fake();
    $this->withoutMiddleware(ThrottleRequests::class);
    $this->travelTo('2027-06-01 09:00:00');
    $this->tenant = procTenant('Manifattura TCO');
    $this->buyer = procMember($this->tenant, 'admin');
    procActAs($this->buyer, $this->tenant);
    config()->set('procurement_rfq.cost_of_capital_annual_percent', 8.0);
    config()->set('procurement_rfq.reference_payment_terms_days', 30);
});

afterEach(fn () => app(TenantContext::class)->clear());

function tcoSupplier(string $name, string $email): string
{
    $supplierId = procSupplier($name);
    Contact::query()->whereKey($supplierId)->update(['email' => $email, 'country' => 'IT']);

    return $supplierId;
}

/**
 * @param  array<string, mixed>  $weights
 * @return array{rfq: array<string, mixed>, tokens: array<string, string>}
 */
function tcoPublishedRfq(object $test, array $suppliers, array $weights): array
{
    $prId = $test->postJson('/api/v1/procurement/requisitions', [
        'title' => 'TCO PR',
        'required_by_date' => '2027-07-10',
        'urgency' => 'medium',
        'currency' => 'EUR',
        'lines' => [['description' => 'Pompa idraulica', 'quantity_requested' => '10', 'uom' => 'PCS', 'estimated_unit_price' => '100.00']],
    ])->assertCreated()->json('id');
    $test->postJson("/api/v1/procurement/requisitions/{$prId}/submit-approval")->assertOk();

    $rfq = $test->postJson('/api/v1/procurement/rfqs/from-requisitions', [
        'purchase_requisition_ids' => [$prId],
        'title' => 'Pompe TCO',
        'currency_code' => 'EUR',
        'submission_deadline' => '2027-06-10T12:00:00Z',
        'sealed_bidding' => false,
        'evaluation_weights' => $weights,
        'supplier_ids' => $suppliers,
    ])->assertCreated()->json('data');

    $test->postJson('/api/v1/procurement/rfqs/'.$rfq['id'].'/publish')->assertOk();

    $tokens = [];
    foreach (Mail::queued(RfqInvitationMail::class) as $mail) {
        $tokens[$mail->to[0]['address']] = $mail->token;
    }

    return ['rfq' => $rfq, 'tokens' => $tokens];
}

test('bid comparison matrix ranks bids on total cost of ownership with duty, insurance, other charges and payment terms', function (): void {
    $cheapForeign = tcoSupplier('Pompe Extra UE', 'extra@pompe.example');
    $localDear = tcoSupplier('Pompe Locali', 'locali@pompe.example');

    $published = tcoPublishedRfq($this, [$cheapForeign, $localDear], [
        'price_weight' => 100,
        'lead_time_weight' => 0,
        'supplier_rating_weight' => 0,
        'payment_terms_weight' => 0,
    ]);
    $lineId = $published['rfq']['lines'][0]['id'];

    $this->flushHeaders();
    // Lowest ticket price, but 10% duty, insurance and charges and payment at once: lands more expensive.
    $this->postJson('/api/v1/public/rfq-portal/'.$published['tokens']['extra@pompe.example'].'/bid', [
        'action' => 'submit',
        'currency_code' => 'EUR',
        'payment_terms_days' => 0,
        'shipping_cost' => '100.00',
        'customs_duty_percent' => '10',
        'insurance_cost' => '50.00',
        'other_landed_charges' => '30.00',
        'lines' => [['rfq_line_id' => $lineId, 'unit_price' => '90.00', 'lead_time_days' => 5]],
    ])->assertOk()
        ->assertJsonPath('data.customs_duty_percent', '10.0000')
        ->assertJsonPath('data.insurance_cost', '50.0000');

    $this->postJson('/api/v1/public/rfq-portal/'.$published['tokens']['locali@pompe.example'].'/bid', [
        'action' => 'submit',
        'currency_code' => 'EUR',
        'payment_terms_days' => 60,
        'shipping_cost' => '20.00',
        'lines' => [['rfq_line_id' => $lineId, 'unit_price' => '98.00', 'lead_time_days' => 5]],
    ])->assertOk();

    procActAs($this->buyer, $this->tenant);
    $this->travelTo('2027-06-10 13:00:00');
    $matrix = $this->getJson('/api/v1/procurement/rfqs/'.$published['rfq']['id'].'/comparison-matrix')
        ->assertOk()
        ->assertJsonPath('data.is_sealed', false)
        ->assertJsonPath('data.evaluation_weights.payment_terms_weight', 0)
        ->json('data');

    $columns = collect($matrix['columns'])->keyBy('supplier_id');
    $extra = $columns[$cheapForeign];
    $local = $columns[$localDear];

    // Extra-EU: net 900 + shipping 100 + insurance 50 = customs value 1050, duty 105, other 30 => landed 1185.
    expect($extra['cost_breakdown']['customs_duty'])->toBe('105.0000')
        ->and($extra['cost_breakdown']['landed_cost'])->toBe('1185.0000')
        ->and($extra['total_landed_cost'])->toBe('1185.0000')
        // Paid at once vs 30 reference days: 1185 * 8% * 30 / 365 = 7.7918
        ->and($extra['financing_cost'])->toBe('7.7918')
        ->and($extra['total_cost_of_ownership'])->toBe('1192.7918');

    // Local: 980 + 20 = 1000 landed; 60 days vs 30 => financing benefit of 6.5753.
    expect($local['total_landed_cost'])->toBe('1000.0000')
        ->and($local['financing_cost'])->toBe('-6.5753')
        ->and($local['total_cost_of_ownership'])->toBe('993.4247')
        ->and($local['is_lowest_total_cost'])->toBeTrue()
        ->and($extra['is_lowest_total_cost'])->toBeFalse();

    // Price-only weights: the TCO winner is also the top scored bid.
    expect($matrix['recommendations']['highest_score_bid_id'])->toBe($local['bid_id'])
        ->and($matrix['columns'][0]['supplier_id'])->toBe($localDear);
});

test('payment terms weight rewards longer terms and the four weights must still sum to 100', function (): void {
    $short = tcoSupplier('Pagamento Anticipato', 'short@pompe.example');
    $long = tcoSupplier('Pagamento Lungo', 'long@pompe.example');

    $published = tcoPublishedRfq($this, [$short, $long], [
        'price_weight' => 50,
        'lead_time_weight' => 10,
        'supplier_rating_weight' => 10,
        'payment_terms_weight' => 30,
    ]);
    $lineId = $published['rfq']['lines'][0]['id'];

    $this->flushHeaders();
    foreach (['short@pompe.example' => 0, 'long@pompe.example' => 90] as $email => $days) {
        $this->postJson('/api/v1/public/rfq-portal/'.$published['tokens'][$email].'/bid', [
            'action' => 'submit',
            'currency_code' => 'EUR',
            'payment_terms_days' => $days,
            'lines' => [['rfq_line_id' => $lineId, 'unit_price' => '100.00', 'lead_time_days' => 5]],
        ])->assertOk();
    }

    procActAs($this->buyer, $this->tenant);
    $this->travelTo('2027-06-10 13:00:00');
    $matrix = $this->getJson('/api/v1/procurement/rfqs/'.$published['rfq']['id'].'/comparison-matrix')->assertOk()->json('data');
    $columns = collect($matrix['columns'])->keyBy('supplier_id');

    expect($columns[$long]['payment_terms_score'])->toBe('100.00')
        ->and($columns[$short]['payment_terms_score'])->toBe('0.00')
        ->and($columns[$long]['weighted_overall_score'])->toBeGreaterThan($columns[$short]['weighted_overall_score']);

    $this->postJson('/api/v1/procurement/rfqs', [
        'title' => 'Bad weights',
        'currency_code' => 'EUR',
        'submission_deadline' => '2027-06-20T12:00:00Z',
        'evaluation_weights' => ['price_weight' => 60, 'lead_time_weight' => 25, 'supplier_rating_weight' => 15, 'payment_terms_weight' => 10],
        'supplier_ids' => [$short],
        'lines' => [['description' => 'x', 'quantity' => '1', 'uom' => 'PCS']],
    ])->assertUnprocessable();
});

test('publishing an RFQ also notifies the portal users of the invited supplier in-app, in their language', function (): void {
    $supplierId = tcoSupplier('Fornitore Portale', 'portal@pompe.example');
    $supplier = Supplier::query()->findOrFail($supplierId);
    $german = sqPortalUser($this->tenant, $supplier, 'OWNER', 'ACTIVE', ['locale' => 'de']);
    $inactive = sqPortalUser($this->tenant, $supplier, 'MEMBER', 'SUSPENDED');

    $published = tcoPublishedRfq($this, [$supplierId], [
        'price_weight' => 60,
        'lead_time_weight' => 25,
        'supplier_rating_weight' => 15,
    ]);

    $notification = SupplierPortalUser::query()->findOrFail($german->id)->notifications()->latest()->first();

    expect($notification)->not->toBeNull()
        ->and($notification->type)->toBe(RfqInvitationPortalNotification::class)
        ->and($notification->data['type'])->toBe('rfq_invitation')
        ->and($notification->data['rfq_id'])->toBe($published['rfq']['id'])
        ->and($notification->data['title'])->toContain('Neue Preisanfrage')
        ->and($notification->data['title_key'])->toBe('RFQ.NOTIFICATION.INVITATION_TITLE')
        ->and(SupplierPortalUser::query()->findOrFail($inactive->id)->notifications()->count())->toBe(0);

    Mail::assertQueued(RfqInvitationMail::class, 1);
});
