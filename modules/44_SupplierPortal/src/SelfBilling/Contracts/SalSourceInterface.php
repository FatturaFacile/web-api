<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\SelfBilling\Contracts;

/**
 * Source of work progress statements (SAL, stati avanzamento lavori) certified for a supplier or subcontractor. The
 * implementation bound by default reads the certifications of the construction trades module; another module with its
 * own progress statements can rebind this contract. Each item is one certified statement, with quantity 1 and the
 * certified amount as unit price; the VAT rate is the one of the agreement.
 */
interface SalSourceInterface extends SelfBillingSourceInterface {}
