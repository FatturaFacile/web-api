// <copyright file="ArtisanalGelatoErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.ArtisanalGelato;

/// <summary>
/// Factory methods for artisanal gelato domain and validation errors.
/// </summary>
public static class ArtisanalGelatoErrors
{
    /// <summary>The technical ingredient does not exist or is not accessible.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException IngredientNotFound() =>
        new("gelato_ingredient_not_found", "The technical ingredient does not exist.", parameters: null);

    /// <summary>The pasteurization or churning lot does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException LotNotFound() =>
        new("gelato_lot_not_found", "The production lot does not exist.", parameters: null);

    /// <summary>The pre-order does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException OrderNotFound() =>
        new("gelato_order_not_found", "The pre-order does not exist.", parameters: null);

    /// <summary>The balanced recipe does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException RecipeNotFound() =>
        new("gelato_recipe_not_found", "The balanced recipe does not exist.", parameters: null);

    /// <summary>No showcase allergen book has been published for the requested location.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException ShowcaseBookNotFound() =>
        new("gelato_showcase_book_not_found", "No showcase has been published for this location.", parameters: null);

    /// <summary>The signed public URL signature is invalid or expired.</summary>
    /// <returns>The exception to throw.</returns>
    public static ForbiddenAccessException InvalidPublicSignature() =>
        new("gelato_public_signature_invalid", "The link signature is invalid or expired.");

    /// <summary>The ingredient code is already taken in this tenant.</summary>
    /// <returns>The exception to throw.</returns>
    public static RequestValidationException IngredientCodeTaken() =>
        RequestValidationException.ForField("code", "The ingredient code has already been taken.");

    /// <summary>The recipe code is already taken in this tenant.</summary>
    /// <returns>The exception to throw.</returns>
    public static RequestValidationException RecipeCodeTaken() =>
        RequestValidationException.ForField("code", "The recipe code has already been taken.");

    /// <summary>The referenced inventory stock item does not exist in this tenant.</summary>
    /// <returns>The exception to throw.</returns>
    public static RequestValidationException StockItemNotFound() =>
        RequestValidationException.ForField("stock_item_id", "The selected stock item does not exist.");

    /// <summary>Creates a 422 business rule violation matching Laravel's MapsGelatoErrors.</summary>
    /// <param name="message">The error message.</param>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException RuleViolation(string message) =>
        new("gelato_rule_violation", message);

    /// <summary>An unknown sub-recipe was referenced.</summary>
    /// <param name="recipeId">The missing sub-recipe identifier.</param>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException UnknownSubRecipe(Guid recipeId) =>
        RuleViolation($"Unknown sub-recipe {recipeId}.");

    /// <summary>An unknown ingredient was referenced.</summary>
    /// <param name="ingredientId">The missing ingredient identifier.</param>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException UnknownIngredient(Guid ingredientId) =>
        RuleViolation($"Unknown ingredient {ingredientId}.");

    /// <summary>The parent base lot does not have enough remaining grams.</summary>
    /// <param name="availableGrams">The remaining grams available.</param>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException ParentLotInsufficientGrams(decimal availableGrams) =>
        RuleViolation(string.Create(CultureInfo.InvariantCulture, $"The parent base lot has only {Math.Round(availableGrams, 2, MidpointRounding.AwayFromZero)} g left."));

    /// <summary>The order cannot transition between the given statuses.</summary>
    /// <param name="current">The current status.</param>
    /// <param name="next">The requested target status.</param>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException InvalidOrderTransition(string current, string next) =>
        RuleViolation($"An order {current} cannot become {next}.");
}
