<?php

declare(strict_types=1);

namespace Modules\CustomFields\Domain\Formula;

use RuntimeException;

/**
 * A formula that does not parse or that uses something outside the closed grammar. The message is a code (CUSTOM_FIELDS.ERR.formula_<code>).
 */
final class FormulaException extends RuntimeException {}
