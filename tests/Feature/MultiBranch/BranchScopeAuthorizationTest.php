<?php

declare(strict_types=1);

use App\Models\Contact;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Str;
use Modules\Invoicing\Models\SalesInvoice;
use Modules\Invoicing\Models\SalesOrder;
use Modules\MultiBranch\Application\Services\ActiveBranchContext;
use Modules\MultiBranch\Models\UserBranchAssignment;

require_once __DIR__.'/MultiBranchSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    mbSetUp($this);
    $this->milan = mbBranch($this->tenant, 'MI', ['rea_office_province' => 'MI', 'rea_local_unit_number' => '1']);
    $this->rome = mbBranch($this->tenant, 'RM', ['rea_office_province' => 'RM', 'rea_local_unit_number' => '2']);
    $this->admin = $this->actor;
    $this->operator = mbUser($this->tenant, 'sales');
    $this->cfo = mbUser($this->tenant, 'accountant');
    $this->warehouse = mbUser($this->tenant, 'member');

    mbInvoice($this->tenant, $this->milan, '100');
    mbInvoice($this->tenant, $this->milan, '200');
    mbInvoice($this->tenant, $this->rome, '300');
    mbInvoice($this->tenant, null, '400');
});

/** Number of invoices the signed-in user sees through the model (the branch scope applies to every query). */
function mbVisibleInvoices(): int
{
    return SalesInvoice::query()->count();
}

test('a company that assigns nobody to a branch does not restrict anyone', function (): void {
    mbActAs($this, $this->operator);

    expect(mbVisibleInvoices())->toBe(4);
});

test('a branch operator sees only the documents of the branches assigned to them', function (): void {
    UserBranchAssignment::create(['tenant_id' => $this->tenant->id, 'user_id' => $this->operator->id, 'branch_id' => $this->milan->id, 'is_default_branch' => true]);

    mbActAs($this, $this->operator);

    // The two invoices of Milan: Rome and the invoice without branch are hidden.
    expect(mbVisibleInvoices())->toBe(2)
        ->and(SalesInvoice::query()->sum('total_net'))->toEqual(300);
});

test('the user that is assigned to two branches sees both and can narrow the view to one', function (): void {
    foreach ([$this->milan, $this->rome] as $branch) {
        UserBranchAssignment::create(['tenant_id' => $this->tenant->id, 'user_id' => $this->operator->id, 'branch_id' => $branch->id]);
    }

    mbActAs($this, $this->operator);
    expect(mbVisibleInvoices())->toBe(3);

    mbActAs($this, $this->operator, (string) $this->rome->id);
    app(ActiveBranchContext::class)->request((string) $this->rome->id);

    expect(mbVisibleInvoices())->toBe(1);
});

test('the consolidated roles and the users granted the view of all branches see every branch', function (): void {
    UserBranchAssignment::create(['tenant_id' => $this->tenant->id, 'user_id' => $this->operator->id, 'branch_id' => $this->milan->id]);
    UserBranchAssignment::create(['tenant_id' => $this->tenant->id, 'user_id' => $this->warehouse->id, 'branch_id' => null, 'can_view_all_branches' => true]);

    mbActAs($this, $this->cfo);
    expect(mbVisibleInvoices())->toBe(4);

    mbActAs($this, $this->admin);
    expect(mbVisibleInvoices())->toBe(4);

    mbActAs($this, $this->warehouse);
    expect(mbVisibleInvoices())->toBe(4);

    // The CFO can look at a single branch.
    mbActAs($this, $this->cfo);
    app(ActiveBranchContext::class)->request((string) $this->rome->id);
    expect(mbVisibleInvoices())->toBe(1);
});

test('a member that is not assigned to any branch sees nothing once the company uses the scoping', function (): void {
    UserBranchAssignment::create(['tenant_id' => $this->tenant->id, 'user_id' => $this->operator->id, 'branch_id' => $this->milan->id]);

    mbActAs($this, $this->warehouse);

    expect(mbVisibleInvoices())->toBe(0);
});

test('the active branch header is refused for a branch the operator is not assigned to and accepted for their own', function (): void {
    UserBranchAssignment::create(['tenant_id' => $this->tenant->id, 'user_id' => $this->operator->id, 'branch_id' => $this->milan->id, 'is_default_branch' => true]);

    mbActAs($this, $this->operator, (string) $this->rome->id);
    $this->getJson(MB_API.'/context')->assertForbidden()->assertJsonPath('code', 'active_branch_forbidden');

    mbActAs($this, $this->operator, (string) $this->milan->id);
    $this->getJson(MB_API.'/context')->assertOk()->assertJsonPath('data.active_branch_id', (string) $this->milan->id);

    mbActAs($this, $this->operator, (string) Str::uuid());
    $this->getJson(MB_API.'/context')->assertNotFound()->assertJsonPath('code', 'active_branch_not_found');
});

test('the context lists only the accessible branches and tells whether the consolidated view is allowed', function (): void {
    UserBranchAssignment::create(['tenant_id' => $this->tenant->id, 'user_id' => $this->operator->id, 'branch_id' => $this->milan->id, 'is_default_branch' => true]);

    mbActAs($this, $this->operator);
    $this->getJson(MB_API.'/context')->assertOk()
        ->assertJsonCount(1, 'data.branches')
        ->assertJsonPath('data.branches.0.branch_code', 'MI')
        ->assertJsonPath('data.default_branch_id', (string) $this->milan->id)
        ->assertJsonPath('data.can_view_all_branches', false)
        ->assertJsonPath('data.scoping_in_use', true);

    mbActAs($this, $this->cfo);
    $this->getJson(MB_API.'/context')->assertOk()->assertJsonCount(2, 'data.branches')->assertJsonPath('data.can_view_all_branches', true);

    // With a branch active the list still offers every accessible branch, so the selector can switch back.
    mbActAs($this, $this->cfo, (string) $this->rome->id);
    $this->getJson(MB_API.'/context')->assertOk()->assertJsonCount(2, 'data.branches')->assertJsonPath('data.active_branch_id', (string) $this->rome->id);
});

test('the branch list endpoint of an operator contains only their branch', function (): void {
    UserBranchAssignment::create(['tenant_id' => $this->tenant->id, 'user_id' => $this->operator->id, 'branch_id' => $this->milan->id]);

    mbActAs($this, $this->operator);

    $this->getJson(MB_API.'/branches')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.branch_code', 'MI');
    $this->getJson(MB_API.'/branches/'.$this->rome->id)->assertNotFound();
});

test('a new document is filed under the branch the user works in', function (): void {
    UserBranchAssignment::create(['tenant_id' => $this->tenant->id, 'user_id' => $this->operator->id, 'branch_id' => $this->milan->id, 'is_default_branch' => true]);
    mbActAs($this, $this->operator);

    $contact = Contact::create(['id' => (string) Str::uuid7(), 'tenant_id' => $this->tenant->id, 'company_name' => 'Cliente Filiale', 'type' => 'customer', 'country' => 'IT']);
    $order = SalesOrder::create(['tenant_id' => $this->tenant->id, 'contact_id' => $contact->id, 'order_number' => 'SO-BR-1', 'date' => '2026-03-01']);

    expect($order->fresh()->branch_id)->toBe((string) $this->milan->id);

    // An explicit branch is kept.
    $explicit = SalesOrder::create(['tenant_id' => $this->tenant->id, 'contact_id' => $contact->id, 'order_number' => 'SO-BR-2', 'date' => '2026-03-01', 'branch_id' => $this->milan->id]);

    expect($explicit->fresh()->branch_id)->toBe((string) $this->milan->id);
});

test('the assignments of a user are managed by the company administrators and replace the previous ones', function (): void {
    $this->putJson(MB_API.'/users/'.$this->operator->id.'/branch-assignments', ['assignments' => [
        ['branch_id' => (string) $this->milan->id, 'is_default_branch' => true],
        ['branch_id' => (string) $this->rome->id],
    ]])->assertOk()->assertJsonCount(2, 'data');

    $this->putJson(MB_API.'/users/'.$this->operator->id.'/branch-assignments', ['assignments' => [
        ['branch_id' => (string) $this->milan->id, 'is_default_branch' => true],
        ['branch_id' => (string) $this->rome->id, 'is_default_branch' => true],
    ]])->assertStatus(422)->assertJsonPath('code', 'default_branch_ambiguous');

    $this->putJson(MB_API.'/users/'.$this->operator->id.'/branch-assignments', ['assignments' => [['branch_id' => null, 'can_view_all_branches' => true]]])->assertOk();
    $this->getJson(MB_API.'/users/'.$this->operator->id.'/branch-assignments')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.can_view_all_branches', true);

    // A sales user may read the context but not change the assignments.
    mbActAs($this, $this->operator);
    $this->putJson(MB_API.'/users/'.$this->cfo->id.'/branch-assignments', ['assignments' => []])->assertForbidden();
});
